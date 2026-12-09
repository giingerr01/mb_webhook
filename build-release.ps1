<#
Copyright (c) 2026 Aditya Sharma (giingerr01)
SPDX-License-Identifier: GPL-3.0-or-later
#>

[CmdletBinding()]
param(
    [string]$Version
)

$ErrorActionPreference = "Stop"

$root = $PSScriptRoot
$solution = Join-Path $root "whook_plugin.sln"
$assemblyInfo = Join-Path $root "Properties\AssemblyInfo.cs"
$releaseDirectory = Join-Path $root "bin\Release"
$binary = Join-Path $releaseDirectory "mb_webhook.dll"
$artifactsDirectory = Join-Path $root "artifacts"

if (-not (Test-Path $solution)) {
    throw "Solution not found: $solution"
}

if (-not (Test-Path $assemblyInfo)) {
    throw "Assembly version file not found: $assemblyInfo"
}

$assemblyInfoText = Get-Content -LiteralPath $assemblyInfo -Raw
$assemblyVersionMatch = [regex]::Match(
    $assemblyInfoText,
    '(?m)^[ \t]*\[assembly:\s*AssemblyVersion\("(?<version>[^"]+)"\)\]'
)
$fileVersionMatch = [regex]::Match(
    $assemblyInfoText,
    '(?m)^[ \t]*\[assembly:\s*AssemblyFileVersion\("(?<version>[^"]+)"\)\]'
)

if (-not $assemblyVersionMatch.Success) {
    throw "AssemblyVersion was not found in $assemblyInfo."
}

if (-not $fileVersionMatch.Success) {
    throw "AssemblyFileVersion was not found in $assemblyInfo."
}

$expectedAssemblyVersion = $fileVersionMatch.Groups["version"].Value

if ([string]::IsNullOrWhiteSpace($Version)) {
    $defaultVersionMatch = [regex]::Match(
        $expectedAssemblyVersion,
        '^(?<version>\d+\.\d+\.\d+)\.0$'
    )
    if (-not $defaultVersionMatch.Success) {
        throw "AssemblyFileVersion must use MAJOR.MINOR.PATCH.0 format to infer the package version."
    }

    $Version = $defaultVersionMatch.Groups["version"].Value
}

if ($Version -notmatch '^\d+\.\d+\.\d+$') {
    throw "Version must use MAJOR.MINOR.PATCH format, for example 3.5.1."
}

$expectedAssemblyVersion = "$Version.0"

if ($assemblyVersionMatch.Groups["version"].Value -ne $expectedAssemblyVersion) {
    throw "Tag/package version $Version does not match AssemblyVersion $($assemblyVersionMatch.Groups["version"].Value). Expected $expectedAssemblyVersion."
}

if ($fileVersionMatch.Groups["version"].Value -ne $expectedAssemblyVersion) {
    throw "Tag/package version $Version does not match AssemblyFileVersion $($fileVersionMatch.Groups["version"].Value). Expected $expectedAssemblyVersion."
}

$packageDirectory = Join-Path $artifactsDirectory "mb_webhook-$Version"
$archive = Join-Path $artifactsDirectory "mb_webhook-$Version.zip"

$nuget = Get-Command nuget -ErrorAction SilentlyContinue
$msbuild = Get-Command msbuild -ErrorAction SilentlyContinue
$dotnet = Get-Command dotnet -ErrorAction SilentlyContinue

if (-not $nuget) {
    throw "NuGet was not found on PATH. Install NuGet CLI so packages.config dependencies can be restored."
}

if (-not $msbuild -and -not $dotnet) {
    throw "MSBuild or dotnet was not found on PATH. Run this script from Developer Command Prompt for VS or Developer PowerShell for VS."
}

$packagesConfig = Join-Path $root "packages.config"
$packagesDirectory = Join-Path $root "packages"

& $nuget.Source restore $packagesConfig `
    -PackagesDirectory $packagesDirectory `
    -NonInteractive
if ($LASTEXITCODE -ne 0) {
    throw "Legacy packages.config restore failed."
}

& $nuget.Source restore $solution -NonInteractive
if ($LASTEXITCODE -ne 0) {
    throw "Solution NuGet restore failed."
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

$builtAssemblyVersion = [System.Reflection.AssemblyName]::GetAssemblyName($binary).Version.ToString()
$builtFileVersion = [System.Diagnostics.FileVersionInfo]::GetVersionInfo($binary).FileVersion

if ($builtAssemblyVersion -ne $expectedAssemblyVersion) {
    throw "Built assembly version $builtAssemblyVersion does not match expected version $expectedAssemblyVersion."
}

if ($builtFileVersion -ne $expectedAssemblyVersion) {
    throw "Built file version $builtFileVersion does not match expected version $expectedAssemblyVersion."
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

Add-Type -AssemblyName System.IO.Compression.FileSystem
$expectedFiles = @{
    "mb_webhook.dll" = $binary
    "LICENSE" = Join-Path $root "LICENSE"
    "README.md" = Join-Path $root "README.md"
}
$zip = [System.IO.Compression.ZipFile]::OpenRead($archive)

try {
    if ($zip.Entries.Count -ne $expectedFiles.Count) {
        throw "Release ZIP has $($zip.Entries.Count) entries; expected exactly $($expectedFiles.Count)."
    }

    foreach ($name in $expectedFiles.Keys) {
        $entries = @($zip.Entries | Where-Object { $_.FullName -ceq $name })
        if ($entries.Count -ne 1) {
            throw "Release ZIP must contain exactly one '$name' entry."
        }

        $entry = $entries[0]
        if ($entry.Length -eq 0) {
            throw "Release ZIP entry '$name' is empty."
        }

        $expectedHash = (Get-FileHash -LiteralPath $expectedFiles[$name] -Algorithm SHA256).Hash
        $entryStream = $entry.Open()
        $sha256 = [System.Security.Cryptography.SHA256]::Create()
        try {
            $entryHash = [BitConverter]::ToString($sha256.ComputeHash($entryStream)).Replace("-", "")
        }
        finally {
            $sha256.Dispose()
            $entryStream.Dispose()
        }

        if (-not [string]::Equals($expectedHash, $entryHash, [StringComparison]::OrdinalIgnoreCase)) {
            throw "Release ZIP entry '$name' does not match the packaged file."
        }
    }
}
finally {
    $zip.Dispose()
}

Write-Host "Release package created: $archive"
