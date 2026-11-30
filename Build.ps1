param([ValidateSet('win-x64', 'win-x86')][string]$Runtime = 'win-x64')
$ErrorActionPreference = 'Stop'
dotnet run --project "$PSScriptRoot/tests/Tests.csproj"
if ($LASTEXITCODE -ne 0) { throw 'A tesztek sikertelenek.' }
dotnet publish "$PSScriptRoot/src/Difer.csproj" -c Release -r $Runtime --self-contained true -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "$PSScriptRoot/kiadas/$Runtime"
if ($LASTEXITCODE -ne 0) { throw 'A fordítás sikertelen.' }
