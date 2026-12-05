# MB Webhook Release Workflow

This repository includes a PowerShell script that builds the MusicBee plugin in
Release configuration and creates a clean distribution archive.

## Prerequisites

Before using the workflow, install:

- Visual Studio with **.NET desktop development**
- **.NET Framework 4.8 Developer Pack**
- NuGet command-line utility
- MSBuild, or a current .NET SDK that provides `dotnet msbuild`

The script is intended to be run from the repository root on Windows.

## Build and Create a Release Package

Open PowerShell in the repository root and run:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\build-release.ps1
```

The default package version is `3.0.0`. This creates:

```text
bin\Release\mb_webhook.dll
dist\mb_webhook-3.0.0.zip
```

The ZIP contains only:

- `mb_webhook.dll`
- `LICENSE`
- `README.md`

The script rebuilds the solution, prevents copying the DLL into a local MusicBee
plugins directory, and removes temporary packaging directories.

## Use a Different Version

Pass a version when preparing a future release:

```powershell
.\build-release.ps1 -Version "3.1.0"
```

This creates:

```text
dist\mb_webhook-3.1.0.zip
```

Use a version that matches the release tag and plugin version. The plugin's
assembly version is maintained separately in
`Properties\AssemblyInfo.cs`.

## Restore and Build Manually

The script performs these main operations. They can also be run manually.

Restore dependencies:

```powershell
nuget restore whook_plugin.sln
```

Build a clean Release package:

```powershell
msbuild whook_plugin.sln `
  /t:Rebuild `
  /p:Configuration=Release `
  /p:Platform="Any CPU" `
  /p:CopyPluginToMusicBee=false
```

If `msbuild` is not available on `PATH`, use `dotnet msbuild`:

```powershell
dotnet msbuild whook_plugin.sln `
  -t:Rebuild `
  -p:Configuration=Release `
  -p:Platform="Any CPU" `
  -p:CopyPluginToMusicBee=false
```

The Release DLL is written to:

```text
bin\Release\mb_webhook.dll
```

## Install a Generated Package

1. Close MusicBee.
2. Extract `mb_webhook-<version>.zip`.
3. Copy `mb_webhook.dll` into the `Plugins` directory of the MusicBee
   installation.

Common installation directory:

```text
C:\Program Files (x86)\MusicBee\Plugins\
```

For a portable MusicBee installation, copy it beside `MusicBee.exe` in:

```text
<MusicBee directory>\Plugins\
```

4. Restart MusicBee.
5. Open **Edit -> Preferences -> Plugins**.
6. Find **Webhook Plugin** and select **Configure**.
7. Enter webhook URLs, enable the required destinations, and save.

## Use the Package on GitHub

The script creates local release artifacts only. It does not publish them.

For a GitHub Release:

1. Build a package with the intended version.
2. Review `dist\mb_webhook-<version>.zip`.
3. Create a GitHub release and add the ZIP as the compiled release asset.
4. Use the source archive only if users need repository source code.

Do not upload `bin\Debug`, PDB files, Visual Studio settings, `obj`, `packages`,
or local machine configuration files.

## Verify a Release

Before publishing or installing a package:

```powershell
Get-Item .\bin\Release\mb_webhook.dll
Get-Item .\dist\mb_webhook-3.0.0.zip
```

Inspect the ZIP contents:

```powershell
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::OpenRead(
    (Resolve-Path .\dist\mb_webhook-3.0.0.zip)
)
$zip.Entries | Select-Object FullName, Length
$zip.Dispose()
```

The archive should contain only `LICENSE`, `README.md`, and `mb_webhook.dll`.

## Troubleshooting

### NuGet restore is not available

Install NuGet command-line tools and ensure `nuget` is on `PATH`, or restore
through Visual Studio.

### MSBuild is not available

Open **Developer Command Prompt for VS** or **Developer PowerShell for VS**,
then run the script. Alternatively, install a .NET SDK and use
`dotnet msbuild`.

### The plugin is missing after installation

- Confirm `mb_webhook.dll` is in the Plugins directory used by that MusicBee
  installation.
- Close all MusicBee processes before replacing the DLL.
- Restart MusicBee.
- Confirm **Webhook Plugin** appears under Preferences -> Plugins.

### Delivery does not work

Check MusicBee's persistent-storage `webhook\webhook_plugin_log.log` file.
Also verify that a destination is enabled and that the Discord, Slack, or
generic HTTP endpoint is reachable.
