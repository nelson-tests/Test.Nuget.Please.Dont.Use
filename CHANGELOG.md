# [4.0.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v3.0.0...v4.0.0) (2026-12-25)


### Bug Fixes

* **calc:** prevent integer overflow in Sum ([8205d9f](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/8205d9f4fd538fd632bcc1b784b6a750379cff77))
* **greeting:** trim white space in WeTestMethod ([631af36](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/631af365ea28739dd6a7aad8cd4abef41ee941c0))


### Features

* **math:** add Min method ([82bdcde](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/82bdcde4e0a3539e738f82dc8c99aced4f25b49c))


### BREAKING CHANGES

* **calc:** Calc.Sum() now returns long instead of int. Recompile
callers, and store the result in a long or cast it with
checked((int)result).

# [3.0.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v2.0.0...v3.0.0) (2026-12-25)


### Bug Fixes

* **math:** prevent integer overflow in Mult ([e0637f5](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/e0637f5b08d6cb6c55a0c2d2d34f7207dbe352de))
* **greeting:** trim white space from the name ([1af36b3](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/1af36b363c9e54738ba69a8a5d672f930b20a2c7))


### Features

* **math:** add Max method ([186e492](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/186e49285a4c46b5f075f97897ab6b2a249f6239))


### BREAKING CHANGES

* **math:** MyTestClass.Mult(int, int) now returns long instead of
int. Recompile callers, and store the result in a long or cast it with
checked((int)result).

# [2.0.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.15.0...v2.0.0) (2026-12-25)


### Bug Fixes

* **calc:** prevent overflow in Mod when dividing by -1 ([b4237c5](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/b4237c50ea70295da123b136f85a2dc43332b9cd))
* **promo:** reject negative ages ([ec05e9f](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/ec05e9f574926234548fb2ee80839c36b00f6d12))


### Features

* **calc:** add Pow method ([70a0896](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/70a0896066f2f2c7c1d3197450acf3149b2117a6))


### BREAKING CHANGES

* **promo:** new Promo(age) now throws ArgumentOutOfRangeException
when age is negative. Validate the age before creating a Promo, or handle
the exception.

# [1.15.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.14.0...v1.15.0) (2026-12-25)


### Bug Fixes

* **calc:** prevent integer overflow in Mult ([192d7a8](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/192d7a8b20384981b82a2fb0a042a3dd54b3468b))
* **calc:** return fractional result from Div ([23b4ede](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/23b4ede39f3fbdd0021844f6793642c03b992a7f))


### Features

* **promo:** add IsMinor method ([fede227](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/fede227aea1b1684e8dd952d596a3f5110a83909))


### BREAKING CHANGES

* **calc:** Calc.Div() now returns the exact quotient instead of the
truncated one, and no longer throws DivideByZeroException when Value2 is
zero: it returns an infinity, or NaN for 0 / 0. Use Math.Truncate on the
result to keep the old value, and check Value2 instead of catching the
exception.

# [1.14.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.13.1...v1.14.0) (2026-12-25)


### Features

* add .NET 11 support ([ba95710](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/ba9571083397e388a49ad739a3c9d5d91c1df241))
* **calc:** add Mod method ([9c38720](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/9c387205315ebf5e1818585679d669d192bb72ed))

## [1.13.1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.13.0...v1.13.1) (2026-08-15)


### Bug Fixes

* fix message ([d936f20](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/d936f2054a5ccbaf3ccf9d32fd7a270b2c40bb06))

# [1.13.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.12.3...v1.13.0) (2026-02-01)


### Features

* add support for .NET 10.0 ([3181c3a](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/3181c3a08c56b17bcb1ec947fc1020b32d33d7a0))

## [1.12.3](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.12.2...v1.12.3) (2026-01-23)


### Bug Fixes

* welcome ([ca21bcd](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/ca21bcd9d34ac1f005be85e0744136c3da02b0b0))

## [1.12.2](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.12.1...v1.12.2) (2026-01-23)


### Bug Fixes

*  Welcome ([4b98481](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/4b98481a1a5863079b16b69e06a316442670f14f))

## [1.12.1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.12.0...v1.12.1) (2025-01-25)


### Bug Fixes

* tests ([3d1ec1e](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/3d1ec1e2c286e404e2ed0dcf61d86780fc31b904))

# [1.12.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.11.2...v1.12.0) (2024-11-18)


### Bug Fixes

* Update xunit.runner.visualstudio package references ([e7b8c5f](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/e7b8c5f89e8e62430ea16f78ea4b89d5576fa3e6))


### Features

* Added support to .NET9 ([4c2dc1a](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/4c2dc1a5f3132d5c41fb18f45acfb1a593d38445))

## [1.11.2](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.11.1...v1.11.2) (2024-10-10)


### Bug Fixes

* Welcome message ([2170cbd](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/2170cbdd736f4daf3add1fd79de6edc17d6d11d8))

## [1.11.1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.11.0...v1.11.1) (2024-10-05)


### Bug Fixes

* Welcome message ([8e72756](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/8e72756e8d679fbb7ebd2dba7d8b839447d0b124))

# [1.11.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.10.0...v1.11.0) (2024-10-05)


### Features

* new feature 6 ([9a496c5](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/9a496c55e29f77801632ad0df333daa5567d2185))

# [1.10.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.9.1...v1.10.0) (2024-10-05)


### Features

* new feature ([596ae5a](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/596ae5a6c7401c58dbb65a212d4baa7b3dab616a))

## [1.9.1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.9.0...v1.9.1) (2024-10-05)

# [1.9.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.8.3...v1.9.0) (2024-10-05)


### Features

* Added new Sum ([d63ca4d](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/d63ca4da3dcba009b3255517249132cd03ed8de7))

## [1.8.3](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.8.2...v1.8.3) (2024-10-05)

## [1.8.2](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.8.1...v1.8.2) (2024-10-05)


### Performance Improvements

* testing two ([7c256bf](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/7c256bf65a27fed0cff7c5cfa688169ea416ab39))

## [1.8.1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.8.0...v1.8.1) (2024-10-05)

# [1.8.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.7.0...v1.8.0) (2024-10-02)


### Features

* Add multiplication operation in Calc class ([3e59974](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/3e59974d29ba052a21caeb03a99f881a756e6fc5))

# [1.7.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.6.0...v1.7.0) (2024-09-13)


### Features

* Added div ([dbc86b0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/dbc86b0a52f5c4d5e79e4f4e9daf6a62413366cb))

# [1.6.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.5.0...v1.6.0) (2023-11-18)


### Features

* Added method div ([dcaff8d](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/dcaff8d20788607ae30e890991beb65fb160f797))

# [1.5.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.4.0...v1.5.0) (2023-11-18)


### Features

* Added support to .NET8 ([1142c89](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/1142c89818d9f268427827a94ad2afd9649d7619))

# [1.4.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.3.0...v1.4.0) (2023-11-16)


### Features

* Added method `Sub` ([fb0b553](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/fb0b553911d1334c4084b5d6eabb4cea2d18ca32))

# [1.3.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.2.0...v1.3.0) (2023-09-02)


### Features

* Added Sum method ([6ef4951](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/6ef4951a1db23f72f1640e560fcbf2878ecc6b63))

# [1.2.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.1.0...v1.2.0) (2023-08-06)


### Features

* WeTestMethod ([bbad185](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/bbad185b42e57a447235612b3d1a45e34d56abdd))

# [1.1.0](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.0.2...v1.1.0) (2023-08-06)


### Features

* new method `YourTestMethod` ([d6faa4e](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/d6faa4e96186c180f194613480008dfd5565aabc))

## [1.0.2](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.0.1...v1.0.2) (2023-06-04)


### Bug Fixes

* test3 ([a75ef58](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/a75ef5824cb02f0984cdf886c223ed9924c19ab8))

## [1.0.1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/compare/v1.0.0...v1.0.1) (2023-06-04)


### Bug Fixes

* test deploy ([23f32c1](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/23f32c1892e3b44f99512752064737de0609f343))
* test deploy 2 ([12e313e](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/12e313ebffd45ed8cf239c30233611bb82e5489e))

# 1.0.0 (2023-04-29)


### Bug Fixes

* Message ([d6b6114](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/d6b61142672e667694ce4a9cb569b3c965a317be))


### Features

* kickoff ([ad37c6c](https://github.com/nelson-tests/Test.Nuget.Please.Dont.Use/commit/ad37c6c46fe0de0282c41a02b95b65c3fbfcca11))
