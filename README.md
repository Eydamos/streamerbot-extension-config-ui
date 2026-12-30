# Streamer.bot Config UI

[![Build](https://github.com/Eydamos/streamerbot-extension-config-ui/actions/workflows/build.yml/badge.svg)](https://github.com/Eydamos/streamerbot-extension-config-ui/actions/workflows/build.yml)
[![Format](https://github.com/Eydamos/streamerbot-extension-config-ui/actions/workflows/format.yml/badge.svg)](https://github.com/Eydamos/streamerbot-extension-config-ui/actions/workflows/format.yml)
[![Release](https://img.shields.io/github/v/release/Eydamos/streamerbot-extension-config-ui?include_prereleases)](https://github.com/Eydamos/streamerbot-extension-config-ui/releases)
[![License](https://img.shields.io/badge/license-PolyForm%20Noncommercial%201.0.0-blue)](LICENSE)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8.1-512bd4)

A small library for [Streamer.bot](https://streamer.bot) that gives extensions an easy way to open a configuration UI.
Complex configurations become simple to edit for end users, and the resulting configuration is stored as JSON in a
global variable.

> **Status:** Early development. Not usable yet.

## Installation

1. Download the latest `ExtensionConfigUi.dll` from the
   [Releases](https://github.com/Eydamos/streamerbot-extension-config-ui/releases) page.
2. Place it in the `dlls` folder inside your Streamer.bot directory. If the folder does not exist, create it.
3. Restart Streamer.bot.

### Verifying a download

Each release contains `ExtensionConfigUi.dll` and `ExtensionConfigUi.dll.sha256`. To check that the download is intact,
compare the SHA-256 hash of the DLL with the content of the `.sha256` file:

```
sha256sum --check ExtensionConfigUi.dll.sha256
```

On Windows without `sha256sum`, use `Get-FileHash ExtensionConfigUi.dll` in PowerShell.

The DLL also has a signed build provenance attestation that proves it was built by this repository's release workflow.
Verify it with the [GitHub CLI](https://cli.github.com):

```
gh attestation verify ExtensionConfigUi.dll --repo Eydamos/streamerbot-extension-config-ui
```

## Usage

In a C# action, add `ExtensionConfigUi.dll` on the **References** tab. Describe the config and show the window:

```csharp
using ExtensionConfigUi.Api;
using ExtensionConfigUi.Api.Results;

ConfigDefinition definition = ConfigBuilder
    .Create("anna", "subathon")
    .Text("greeting", f => f.Label("Greeting").Default("Welcome!"))
    .Build();

ConfigUiResult result = ConfigUi.Show(definition, CPH);
```

Read the saved values in any action with `new ConfigReader(CPH, "subathon", "anna")`. The
[wiki](https://github.com/Eydamos/streamerbot-extension-config-ui/wiki) describes all of it.

## Documentation

The documentation lives in the [wiki](https://github.com/Eydamos/streamerbot-extension-config-ui/wiki). Its source is
`docs/wiki` in this repository and is copied to the wiki automatically on every merge to `master`.

## Building from source

Requirements:

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (pinned in `global.json`; or JetBrains Rider / Visual Studio)
- .NET Framework 4.8.1 targeting pack
- Internet access on the first build (see below)

```
dotnet build -c Release
```

The project references DLLs from Streamer.bot. On the first build, the matching Streamer.bot version is downloaded
automatically from streamer.bot into the (Git-ignored) `.streamerbot` folder, so no local installation is needed.

The output is written to `ExtensionConfigUi\bin\Release\ExtensionConfigUi.dll`.

### Local configuration (optional)

To change the defaults, copy `Local.example.props` to `Local.props` (in the repository root, next to the `.slnx` file)
and edit it. `Local.props` is ignored by Git, so your local settings are never committed.

- `StreamerBotVersion`: build against a specific Streamer.bot version. The default is set in `Directory.Build.props`.
- `StreamerBotDir`: build against your own Streamer.bot installation instead of downloading one.

Both can also be passed on the command line, for example
`dotnet build -c Release -p:StreamerBotDir="D:\Path\To\Streamer.bot"`.

## Versioning and releases

This project uses [Semantic Versioning](https://semver.org). The version is derived from Git tags of the form
`vMAJOR.MINOR.PATCH` (for example `v1.2.0`) by [MinVer](https://github.com/adamralph/minver). Builds between two tags
get a pre-release version such as `1.2.1-alpha.0.5`.

Releases are automated with [release-please](https://github.com/googleapis/release-please). It derives the next version
and `CHANGELOG.md` from the [Conventional Commits](#commit-messages) on `master` and keeps a release pull request up to
date. Merging that pull request creates the `vMAJOR.MINOR.PATCH` tag and a draft GitHub release. A GitHub Actions
workflow builds the library, attaches `ExtensionConfigUi.dll`, its SHA-256 checksum and a build provenance attestation
to the draft and then publishes it (published releases are immutable and accept no new assets). The release pull request
is created with the token of a GitHub App (secrets `APP_ID` and `APP_PRIVATE_KEY`), so that its checks run without a
manual approval.

The first release is `0.1.0`. While the API is not stable, the version stays below `1.0.0`: a `feat` raises the minor
version, a `fix` the patch version. `1.0.0` is released on purpose with a `Release-As: 1.0.0` footer in a commit.

## Contributing

Contributions are welcome. See [CONTRIBUTING.md](CONTRIBUTING.md) for how to build, format and submit changes, and for
the commit message conventions.

## License

Licensed under the [PolyForm Noncommercial License 1.0.0](LICENSE). You may use, copy, modify and distribute this
software for noncommercial purposes only.
