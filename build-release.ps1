<#
Copyright (c) 2026 Aditya Sharma (giingerr01)
SPDX-License-Identifier: GPL-3.0-or-later
#>

[CmdletBinding()]
param(
    [string]$Version = "3.0.0"
)

$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
$solution = Join-Path $root "whook_plugin.sln"
$project = Join-Path $root "whook_plugin.csproj"
$releaseDirectory = Join-Path $root "bin\Release"
$binary = Join-Path $releaseDirectory "mb_webhook.dll"
$artifactsDirectory = Join-Path $root "artifacts"
$packageDirectory = Join-Path $artifactsDirectory "mb_webhook-$Version"
$archive = Join-Path $artifactsDirectory "mb_webhook-$Version.zip"

if (-not (Test-Path $solution)) {
    throw "Solution not found: $solution"
}

$nuget = Get-Command nuget -ErrorAction SilentlyContinue
$msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue

if (-not $msbuild -and -not $dotnet) {
    throw "MSBuild or dotnet was not found on PATH. Run this script from Developer Command Prompt for VS or Developer PowerShell for VS."
}

if ($nuget) {
    & $nuget.Source restore $solution
    if ($LASTEXITCODE -ne 0) {
        throw "NuGet package restore failed."
    }
}

if ($msbuild) {
    & $msbuild.Source $solution `
        /t:Rebuild `
        /p:Configuration=Release `
        /p:Platform="Any CPU" `
        /p:CopyPluginToMusicBee=false `
        /m
}
else {
    & $dotnet.Source msbuild $solution `
        /t:Rebuild `
        /p:Configuration=Release `
        /p:Platform="Any CPU" `
        /p:CopyPluginToMusicBee=false `
        /m
}

if ($LASTEXITCODE -ne 0) {
    throw "Release build failed."
}

if (-not (Test-Path $binary)) {
    throw "Expected plugin binary was not produced: $binary"
}

New-Item -ItemType Directory -Path $artifactsDirectory -Force | Out-Null

if (Test-Path $packageDirectory) {
    Remove-Item -LiteralPath $packageDirectory -Recurse -Force
}

New-Item -ItemType Directory -Path $packageDirectory | Out-Null
Copy-Item -LiteralPath $binary -Destination $packageDirectory
Copy-Item -LiteralPath (Join-Path $root "LICENSE") -Destination $packageDirectory
Copy-Item -LiteralPath (Join-Path $root "README.md") -Destination $packageDirectory

if (Test-Path $archive) {
    Remove-Item -LiteralPath $archive -Force
}

Compress-Archive -Path (Join-Path $packageDirectory "*") -DestinationPath $archive

Remove-Item -LiteralPath $packageDirectory -Recurse -Force

Write-Host "Release package created: $archive"
