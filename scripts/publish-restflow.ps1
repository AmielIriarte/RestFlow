param(
    [string]$Configuration = "Release",
    [string]$OutputPath = ""
)

$ErrorActionPreference = "Stop"

$root = Resolve-Path (Join-Path $PSScriptRoot "..")

if ([string]::IsNullOrWhiteSpace($OutputPath)) {
    $OutputPath = Join-Path $root "publish\RestFlow"
}

dotnet build (Join-Path $root "RestFlow.sln") --no-restore -m:1 -c $Configuration
dotnet publish (Join-Path $root "UI\UI.csproj") --no-restore /m:1 -c $Configuration -o $OutputPath

Write-Host "Publicado en: $OutputPath"
