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

The default package version is read from `Properties\AssemblyInfo.cs`. With
version `3.5.1`, this creates:

```text
bin\Release\mb_webhook.dll
artifacts\mb_webhook-3.5.1.zip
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
.\build-release.ps1 -Version "3.6.0"
```

This creates:

```text
artifacts\mb_webhook-3.6.0.zip
```

The script checks that the version matches both assembly version attributes,
then verifies that the built DLL has the expected assembly and file versions.
It also verifies that the ZIP contains exactly `mb_webhook.dll`, `LICENSE`, and
`README.md`, with each entry matching its source file.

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

The settings panel masks webhook URLs by default. Select **Show URLs** to
review them. URLs are protected using Windows DPAPI for the current Windows
user; existing plaintext settings are migrated when saved. Each destination
has a **Test** button that sends a sample message to that endpoint, so it may
post visibly in the destination. Artwork lookup is disabled by default; turn
it on only if you want track details sent to iTunes to find album art.

For Discord playback updates, the plugin creates one message and edits that
message for later tracks. Its message ID is stored with the settings so the
same message can be reused after restarting MusicBee. Changing the Discord
webhook clears the saved ID; if the message was deleted, the plugin creates a
replacement. The Discord **Test** button always sends a separate sample
message.

## Publish a GitHub Release

To publish, update both assembly version attributes in
`Properties\AssemblyInfo.cs` to `MAJOR.MINOR.PATCH.0`, commit the change, then
push a matching `vMAJOR.MINOR.PATCH` tag. For example:

```powershell
git tag v3.5.1
git push origin v3.5.1
```

The GitHub Actions release workflow builds the tagged source on Windows,
checks the tag against the assembly and built DLL versions, validates the ZIP
contents, and publishes the ZIP as a GitHub Release asset with generated
release notes. A mismatch or invalid package fails the workflow without
publishing a release.

Do not upload `bin\Debug`, PDB files, Visual Studio settings, `obj`, `packages`,
or local machine configuration files.

## Verify a Release

Before publishing or installing a package:

```powershell
Get-Item .\bin\Release\mb_webhook.dll
Get-Item .\artifacts\mb_webhook-3.5.1.zip
```

Inspect the ZIP contents:

```powershell
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::OpenRead(
    (Resolve-Path .\artifacts\mb_webhook-3.5.1.zip)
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
