dotnet tool restore
dotnet restore
dotnet build --no-restore
pushd tests\Test.Nuget.Please.Dont.Use.Tests
dotnet stryker -p Test.Nuget.Please.Dont.Use.csproj --reporter json --reporter cleartext --reporter html -o
popd
