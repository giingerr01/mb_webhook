# MB Webhook

A webhook plugin for [MusicBee](https://getmusicbee.com/) that sends **Now Playing** information whenever the current track changes.

**Project author:** Aditya Sharma (giingerr01)  
**Project started:** 2026

MB Webhook supports:

- **Discord** — rich embed notifications
- **Slack** — Block Kit notifications
- **Generic HTTP Webhooks** — structured JSON sent to any compatible HTTP endpoint

The plugin targets **.NET Framework 4.8** and runs on Windows with MusicBee.

For a step-by-step guide to building, packaging, and publishing a release,
see [USAGE.md](USAGE.md).

## Installation

### Requirements

- Windows
- A compatible [MusicBee](https://getmusicbee.com/) installation
- [.NET Framework 4.8 or later](https://dotnet.microsoft.com/download/dotnet-framework/net48) for the plugin runtime
- For source builds: Visual Studio with the **.NET desktop development** workload and the **.NET Framework 4.8 Developer Pack**

The project targets **.NET Framework 4.8**, uses the **AnyCPU** configuration, and is a MusicBee General plugin implemented by `MusicBeePlugin.Plugin`. The build produces a class-library DLL named `mb_webhook.dll`. Its version is declared in [Properties/AssemblyInfo.cs](Properties/AssemblyInfo.cs).

### Method A: Install a precompiled release

Recommended for ordinary MusicBee users.

1. Open the [GitHub Releases page](https://github.com/giingerr01/mb_webhook/releases) and download the latest `mb_webhook-<version>.zip` asset.
2. Verify that the asset is a ZIP file from the Releases section, not a source-code archive.
3. Extract the ZIP to a temporary folder. A release package contains `mb_webhook.dll`, `LICENSE`, and `README.md`.
4. Close MusicBee.
5. Copy only `mb_webhook.dll` into the MusicBee Plugins directory:

```text
<MusicBee installation directory>\Plugins\
```

For a standard 32-bit-style installation, this is commonly:

```text
C:\Program Files (x86)\MusicBee\Plugins\
```

For a portable installation, use the `Plugins` folder beside `MusicBee.exe`.

MusicBee also maintains plugin configuration in its own persistent storage; a separate DLL is not required in a package because Costura/Fody bundles the managed dependencies into `mb_webhook.dll`.

6. Restart MusicBee.
7. Open **Edit -> Preferences -> Plugins**.
8. Find **Webhook Plugin**, enable it if necessary, and select **Configure**.
9. Enter each webhook URL separately, enable the required destinations, and select **Save**.

The settings are stored by MusicBee in a `webhook\webhooks.json` file under MusicBee's persistent-storage directory. The plugin creates it after initialization or when settings are saved.

The settings panel masks webhook URLs by default and stores them protected with
Windows DPAPI for the current Windows user. Existing plaintext settings remain
readable and are protected the next time they are saved. The **Test** buttons
send sample messages to the selected destination (they are real deliveries,
not dry runs). Album-art lookup is off by default; enabling it sends the
current track's artist, title, and album to iTunes.

For Discord, playback updates reuse one message by editing its saved message
ID, including across MusicBee restarts. Changing the Discord webhook clears
that ID, and a deleted message is replaced automatically. The Discord Test
button sends a separate sample message.

### Method B: Build and install from source

Recommended for developers.

Run the following in **PowerShell** from the repository root:

```powershell
git clone https://github.com/giingerr01/mb_webhook.git
cd mb_webhook

# Restore the packages listed in packages.config and the project package references.
nuget restore whook_plugin.sln

# Build the optimized Release output.
msbuild whook_plugin.sln /t:Rebuild /p:Configuration=Release /p:Platform="Any CPU" /p:CopyPluginToMusicBee=false
```

If `msbuild` is not on `PATH`, open **Developer Command Prompt for VS** and run the command there, or use the Visual Studio MSBuild executable.

For a Visual Studio build:

1. Open `whook_plugin.sln`.
2. Select `Release` and `AnyCPU`.
3. Restore NuGet packages.
4. Build the solution.

The build output is:

```text
bin\Release\mb_webhook.dll
```

Close MusicBee and copy this DLL into the MusicBee Plugins directory described above. Restart MusicBee and enable or configure the plugin. The project uses `bin\Release` for Release builds and `bin\Debug` for Debug builds.

The repository includes [build-release.ps1](build-release.ps1), which performs a clean Release build and creates a ZIP package containing the verified plugin binary, license, and README. Run it from the repository root:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass
.\build-release.ps1
```

The default package version is read from `Properties\AssemblyInfo.cs`; for version 3.5.1 the package is written to `artifacts\mb_webhook-3.5.1.zip`. Pass another version when preparing a future release:

```powershell
.\build-release.ps1 -Version "3.6.0"
```

The script disables automatic copying into a local MusicBee installation.

The script also checks that the requested version matches the assembly
metadata and built DLL, then verifies that the ZIP contains only the expected
files and that their contents match the packaged files. To publish a GitHub
Release, update both assembly version attributes, push a matching
`vMAJOR.MINOR.PATCH` tag, and GitHub Actions will build and publish the
verified ZIP automatically.

### Confirming that the plugin loaded

1. Start MusicBee.
2. Open **Edit -> Preferences -> Plugins**.
3. Confirm that **Webhook Plugin** appears.
4. Configure at least one destination and enable it.
5. Change the currently playing track.
6. Confirm delivery in Discord, Slack, or the receiving HTTP endpoint.

The plugin uses the MusicBee persistent-storage directory to write:

```text
webhook\webhooks.json
webhook\webhook_plugin_log.log
```

The exact parent directory is supplied by the MusicBee API. Review `webhook_plugin_log.log` for initialization, settings, artwork, and webhook delivery errors.

### Uninstallation

1. Close MusicBee.
2. Remove `mb_webhook.dll` from the MusicBee Plugins directory.
3. Restart MusicBee.
4. Optionally remove the `webhook` folder from MusicBee's persistent-storage directory if you also want to delete saved settings and logs.

Do not remove source or package files when uninstalling only the plugin.

### Compatibility and troubleshooting

- **Target framework:** .NET Framework 4.8. This is the runtime requirement established by `whook_plugin.csproj`.
- **Platform:** Windows with the MusicBee application.
- **Architecture:** The project uses `AnyCPU`; no x86-only requirement is declared in the default build.
- **MusicBee versions:** The source establishes API interface revision 43 and API revision 57 as minimums. No broader MusicBee version list or compatibility matrix is established by this repository.
- **Windows versions:** The repository does not declare a specific Windows version.
- **Dependencies:** Newtonsoft.Json 13.0.4 and Fody/Costura are used. Costura packages the managed dependencies into the plugin DLL.

If the plugin does not appear:

- Verify that `mb_webhook.dll` is in the actual MusicBee Plugins directory for the installation being run.
- Close all MusicBee processes before copying or replacing the DLL.
- Confirm that the DLL came from a Release build or a trusted compiled release asset.
- Confirm that the correct `.NET Framework 4.8` runtime/component is available.

If MusicBee reports a missing DLL or initialization failure:

- Verify that the entire plugin package's DLL is not blocked or quarantined by Windows.
- Use the release's unmodified `mb_webhook.dll`; source builds should be Release builds.
- Inspect `webhook_plugin_log.log` in the MusicBee persistent-storage `webhook` directory.
- Disable all destinations before isolating initialization problems.

If webhook delivery fails:

- Confirm that the URL is an absolute HTTP or HTTPS URL.
- Confirm that only the intended destinations are enabled.
- Verify that Discord, Slack, or the receiving service is reachable from the MusicBee computer.
- Check `webhook_plugin_log.log` for HTTP and network exceptions.

These compatibility and installation claims are derived from the project. Actual operation has not been verified in a running MusicBee installation in this environment.

## Showcase

<!-- Replace these placeholders with your actual screenshots -->

### Settings

![MB Webhook Settings](assets/panel.png)

### Discord

![Discord Webhook Example](assets/discord.png)

### Slack

![Slack Webhook Example](assets/slack.png)

### Generic Webhook
The example shown here is a mock: it displays red or purple text in the debug panel based on the artist. It does not control physical lights(just and demonstration). To make lights change color, connect the webhook to a service or custom endpoint that handles the automation and communicates with your smart-home devices.

![Generic Webhook Example](assets/node-red.png)

## Discord Setup

MB Webhook uses a Discord **Incoming Webhook**.

To create one:

1. Open the Discord server and choose the channel where Now Playing notifications should appear.
2. Open **Edit Channel → Integrations → Webhooks**.
3. Select **New Webhook**.
4. Choose the destination channel and optionally give the webhook a name.
5. Select **Copy Webhook URL**.
6. Paste the URL into the **Discord URL** field in MB Webhook's settings.
7. Select **Save**.

When the track changes, MB Webhook will send a rich Discord embed containing available track information and artwork.

> [!WARNING]
> Treat webhook URLs like credentials. Anyone with access to the URL may be able to post messages through that webhook. Do not publish or commit webhook URLs.

---

## Slack Setup

MB Webhook uses a Slack **Incoming Webhook**.

To create one:

1. Go to the Slack API website and create or select a Slack app.
2. Open **Incoming Webhooks** for the app.
3. Enable **Activate Incoming Webhooks**.
4. Select **Add New Webhook to Workspace**.
5. Choose the channel where MusicBee notifications should appear.
6. Authorize the app.
7. Copy the generated **Webhook URL**.
8. Paste it into the **Slack URL** field in MB Webhook's settings.
9. Select **Save**.

MB Webhook sends track information using Slack Block Kit formatting with available album artwork.

> [!WARNING]
> Keep the Slack webhook URL private. It grants permission to post through that webhook.

---

## Generic HTTP Webhook

The **Custom URL** option can send MusicBee track-change events to any endpoint that accepts an HTTP `POST` containing JSON.

This makes MB Webhook usable with tools and services such as:

- Node-RED
- n8n
- Home Assistant
- Custom servers and APIs
- Personal dashboards
- Automation workflows

Enter your endpoint in the **Custom URL** field and select **Save**.

For example:

```text
http://localhost:1880/musicbee
```

The receiving endpoint must be reachable from the computer running MusicBee and accept:

```http
POST
Content-Type: application/json
```

### Payload

Generic webhooks use schema version `1`.

Example:

```json
{
  "schemaVersion": 1,
  "event": "track_changed",
  "timestamp": "2026-01-01T12:00:00+00:00",
  "player": {
    "name": "MusicBee",
    "status": null
  },
  "track": {
    "title": "Track title",
    "artist": "Artist name",
    "album": "Album name",
    "year": 2026,
    "genre": "Genre",
    "albumArtist": "Album artist",
    "durationMs": 210000
  },
  "audio": {
    "bitrateKbps": "320",
    "sampleRateHz": "44100",
    "bitdepth": 0,
    "channels": 0,
    "codec": "MP3"
  },
  "art": {
    "url": "https://example.com/artwork.jpg"
  }
}
```

Values depend on the metadata available for the current track. Some properties, including artwork, may be unavailable.

---

## Track Information

Depending on the destination and available MusicBee metadata, MB Webhook can send information including:

- Track title
- Artist
- Album
- Album artist
- Genre and year
- Duration
- Bitrate and audio information
- Album artwork

Artwork is looked up using the iTunes Search API when available.

Notifications are sent when the current track changes. MB Webhook only sends outbound HTTP requests — it does **not** host a webhook server.

---

## Troubleshooting

If a webhook is not working:

1. Check that the webhook URL was copied correctly.
2. Make sure the destination webhook is still active.
3. Save the settings again and change the currently playing track.
4. Check `webhook_plugin_log.log` for HTTP or network errors.

For Generic webhooks, make sure the endpoint is reachable from the MusicBee computer and accepts JSON `POST` requests.

## License

MB Webhook is licensed under the [GNU General Public License v3 or later](LICENSE).
