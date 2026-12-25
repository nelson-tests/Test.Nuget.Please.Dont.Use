# Require minimum code coverage (GitHub ruleset)

How to block pull requests that fall below a minimum line coverage, using GitHub's built-in
**Code Quality** coverage feature and a branch ruleset.

![Ruleset option](images/ruleset-require-minimum-code-coverage.png)

> **Status:** public preview on GitHub (the feature can change). Requires GitHub Team or Enterprise Cloud,
> or an org that has Code Quality available. In the docs the rule is called **Restrict code coverage**;
> the ruleset UI may label it **Require minimum code coverage**.

## How it works

1. A CI workflow runs the tests and produces a **Cobertura XML** report.
2. The step `actions/upload-code-coverage` uploads it to GitHub (needs `code-quality: write`).
3. This must happen on **both** `main` (baseline) and every pull request (comparison).
4. The ruleset rule compares the uploaded **line coverage** against two optional thresholds:
   - **Minimum line coverage percentage**: block if the PR's aggregated coverage is below it.
   - **Maximum line coverage drop**: block if coverage falls by more than N points versus `main`.
   - `0` disables a threshold.
5. The rule **does not wait** for uploads. If no coverage exists for the commit, the merge is *not* blocked.
   So the job that uploads coverage must also be a **required status check**.

## What was already in this project

| Need | Status |
|---|---|
| Coverage collector (`coverlet.collector`) in the test project | Already there |
| Combined Cobertura report (`Cobertura.xml` via ReportGenerator) | Already produced by `.github/workflows/tests.yml` |
| Upload to GitHub Code Quality | **Added** in `tests.yml` (see below) |
| Run on `main` to create the baseline | **Added** (`push` trigger on `main`) |

## Changes made to `.github/workflows/tests.yml`

- Trigger: added `push` on `main` (paths `src/**`, `tests/**`) so a baseline exists.
- Job permission: added `code-quality: write`.
- Checkout: `ref: ${{ github.event.pull_request.head.sha || github.sha }}`, so line numbers map to the PR diff (not the merge commit).
- New step after "Upload Combined Coverage":

```yaml
- name: "Upload Coverage to GitHub Code Quality"
  if: github.event_name != 'pull_request' || github.event.pull_request.head.repo.full_name == github.repository
  uses: actions/upload-code-coverage@2b21a77928be8d5168c2b9581a67f2adbebacc52 # v1
  with:
    file: Cobertura.xml
    language: C#
    label: code-coverage/dotnet
```

The action is pinned to a commit SHA like the other actions in this repo. Dependabot keeps it updated.
The `if` skips fork PRs, which do not get a write token.

> Caveat: `tests.yml` also runs old SDKs (netcoreapp3.1 to net9). Coverage from all target frameworks is merged
> into one report, which is what we upload.

## One-time setup in the GitHub UI (repo admin)

Current state (checked): **Code Quality is not enabled** on this repository.

![Code quality disabled](images/code-quality-settings-disabled.jpg)

### Step 1: Enable Code Quality
`Settings` > `Security and quality` > `Code quality` > **Enable code quality**.

- The settings page warns about Actions-minutes charges. See [Costs](#costs) below: for this public repo it should be free.
- Do **not** turn on the *AI findings* scans (they use paid AI credits). Coverage does not need them.
- GitHub may open a PR with an AI-generated coverage workflow. You do not need it, because `tests.yml` already uploads
  coverage. Close that PR, or merge it only if you want its workflow instead (avoid uploading twice).

### Step 2: Merge the workflow change, and get a baseline
1. Merge the `tests.yml` change to `main`.
2. Wait for the `Tests` workflow to finish on `main`. This uploads the baseline.
3. Open a PR and check for a `github-code-quality[bot]` comment with the coverage summary.

### Step 3: Edit the existing `main` ruleset
`Settings` > `Rules` > `Rulesets` > **main** (`/settings/rules/30171300`). It is `Active` and targets the default branch.

1. Under **Security & Quality**, tick **Require minimum code coverage** (currently **unticked**, circled in the first image).
2. Set the thresholds. Suggested start for this small project:
   - Minimum line coverage percentage: `80`
   - Maximum line coverage drop: `2`
3. **Save changes**.

Tip: to test safely, temporarily set the ruleset's enforcement to `Evaluate`, then back to `Active`.

### Step 4: Required status check for the upload job (already done)
The `main` ruleset already has **Require status checks to pass** with **`Test project`**, the job in `tests.yml` that uploads
coverage. Nothing to change. If you ever rename that job, update the required check, otherwise a PR can merge before coverage is
uploaded and the rule will not block it.

![Required status checks](images/ruleset-main-required-checks-list.jpg)

Required checks currently in the ruleset: `CodeQL`, `CodeQL Analyze (csharp)`, `Test Summary`,
`Sonar Scanner and Mutation Tests`, `NuGet vulnerabilities`, `Markdown link check`, `Test project`.

### Already set in the `main` ruleset (for reference)
- Require a pull request before merging (needed: the coverage rule only applies to changes merged through a PR)
- Require status checks, with "up to date before merging"
- Require code scanning results (CodeQL and SonarCloud: High or higher)
- Require code quality results (Errors). Note: **this has no effect until Code Quality is enabled** (Step 1)
- Require signed commits

## Costs

Code Quality billing has three parts ([GitHub Code Quality billing](https://docs.github.com/en/billing/concepts/product-billing/github-code-quality)):

| Part | What it is | This repo (public, owned by an organization) |
|---|---|---|
| GitHub Actions minutes | Code Quality scans run as Actions workflows | Free: minutes are free on public repositories |
| Per-committer license | Each unique active committer (pushed in the last 90 days) uses one license | **Assume it is charged: $10 per active committer per month.** The docs say public org repos can enable Code Quality without a paid plan, but do not say the license is waived, and the confirmation dialog (below) shows no public-repo exemption |
| AI credits | Only for AI findings and "assign findings to Copilot" (1 credit = $0.01) | Only if you turn those on. Coverage does not need them |

The confirmation dialog shown when clicking **Enable code quality** lists these costs:

![Enable Code Quality dialog](images/enable-code-quality-cost-dialog.png)

> An earlier version of this guide said it should be free for public repos. That was an inference, not confirmed.
> Click **Cancel** if you do not want to pay.

Requirements and limits:
- Only **organization-owned** repositories can enable Code Quality. Personal repositories cannot, public or private.
- Public repositories in an organization on GitHub Free can enable it. Private or internal repositories need a paid plan and billing set up.
- If the repository becomes private (or the organization is downgraded to Free), CodeQL scans are skipped.

## Verify

- [ ] PR shows a `github-code-quality[bot]` comment with coverage % and per-file changes.
- [ ] Temporarily set the minimum to `100` in `Evaluate` mode and confirm the PR reports the violation.
- [ ] Remove tests in a throwaway PR and confirm the merge is blocked.

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| `This file is not a Cobertura XML report` | Upload `Cobertura.xml` (ReportGenerator output), not lcov or opencover. |
| `Coverage upload failed (HTTP 403): Code quality is not enabled for this repository` | Enable Code Quality (Step 1), then re-run the job. The `Test project` job fails until then, and it is a required check. To avoid failing while it is off, add `fail-on-error: false` to the upload step (coverage is then not recorded) |
| `Resource not accessible by integration` | Missing `code-quality: write` in the job permissions. |
| Rule never blocks | No upload for the commit, or the upload job is not a required check. |
| No comment on fork PRs | Expected, forks have no write token (step is skipped). |
| Drop rule seems ignored | There is no baseline: run `Tests` on `main` first. |
| Rule option not visible | Code Quality not enabled, or plan does not include it. |

## Free alternative (no Code Quality)

The ruleset option **Require minimum code coverage** only works with Code Quality (paid, see [Costs](#costs)).
To block low coverage without it, make the coverage step itself fail:

In `.github/workflows/tests.yml`, step "Publish code coverage report" (`irongut/CodeCoverageSummary`):

```yaml
fail_below_min: true   # was false (informative only)
thresholds: "60 80"    # first = minimum that fails the job, second = "good" level
```

The `Test project` job already is a required status check in the `main` ruleset, so a PR below the minimum cannot merge.
In that case also remove the `Upload Coverage to GitHub Code Quality` step (it fails with HTTP 403 while Code Quality is off).
Limits: it checks only the absolute minimum (no "maximum drop vs `main`"), and there is no `github-code-quality[bot]` comment
(the existing sticky coverage comment from `tests.yml` stays).

Another free option: SonarCloud's quality gate (coverage on new code), already analyzed by `sonarcloud-and-mutations.yml`.

## SonarCloud vs this rule

The project already enforces quality via SonarCloud (`sonarcloud-and-mutations.yml`, coverage from `dotnet-coverage`).
The two are independent: SonarCloud has its own quality gate (coverage on new code), while this GitHub rule uses the
coverage uploaded by `tests.yml`. Use one, or both with consistent thresholds.

## References

- [GitHub Code Quality billing](https://docs.github.com/en/billing/concepts/product-billing/github-code-quality)
- [Setting code coverage thresholds for pull requests](https://docs.github.com/en/code-security/how-tos/maintain-quality-code/restrict-code-coverage)
- [Setting up code coverage for your repository](https://docs.github.com/en/code-security/how-tos/maintain-quality-code/set-up-code-coverage)
- [`actions/upload-code-coverage`](https://github.com/actions/upload-code-coverage)
