[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Lookup.Twemoji?style=flat-square&label=license&color=blue&logo=opensourceinitiative&logoColor=white)](https://github.com/SkyCD/SkyCD.Lookup.Twemoji/blob/main/LICENSE)
[![Release](https://img.shields.io/github/v/tag/SkyCD/SkyCD.Lookup.Twemoji?style=flat-square&sort=semver&logo=github&logoColor=white&label=release&color=brightgreen)](https://github.com/SkyCD/SkyCD.Lookup.Twemoji/releases)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Lookup.Twemoji/ci.yml?style=flat-square&branch=main&logo=github&logoColor=white&label=build)](https://github.com/SkyCD/SkyCD.Lookup.Twemoji/actions/workflows/ci.yml?branch=main)
[![NuGet downloads](https://img.shields.io/nuget/dt/SkyCD.Lookup.Twemoji?style=flat-square&logo=nuget&logoColor=white&label=NuGet%20downloads)](https://www.nuget.org/packages/SkyCD.Lookup.Twemoji)
[![.NET](https://img.shields.io/badge/dynamic/xml?url=https%3A%2F%2Fraw.githubusercontent.com%2FSkyCD%2FSkyCD.Lookup.Twemoji%2Fmain%2FSkyCD.Lookup.Twemoji.csproj&query=%2F%2FTargetFramework%5B1%5D&label=.NET&color=512BD4&logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/core/versions/)

# SkyCD.Lookup.Twemoji

SkyCD.Lookup.Twemoji finds a small, consistent picture for a concept or a text emoji. The pictures are the
[Twemoji](https://github.com/twitter/twemoji) set, packed inside the library itself, so a program never downloads
artwork while it runs. A caller hands over an emoji or an artwork name and gets that artwork's icon record, or
nothing when the pack has no such picture. No user interface toolkit is involved, so the lookup behaves the same in a
console program or a service.

## Why this library?

The artwork ships inside the package. The build embeds a Unicode-to-name map extracted from the upstream
[Iconify](https://github.com/iconify/icon-sets) Twemoji collection (`tools/ExtractTwemojiCharacters.cs`), and the icon
bodies come from the [IconifyBundle.Twemoji](https://github.com/Papyrine/IconifyBundle) package, which is the only
direct dependency, so a lookup never goes online. Nothing pulls in Avalonia or WinForms: a lookup returns icon data and
the calling application draws it. `TwemojiAssetCatalog` is the only entry point, and its two backing dictionaries load
through `Lazy` on first use, so every later lookup is a dictionary read.

## Installation

### From the SkyCD NuGet feed

The package is published to GitHub Packages, not to nuget.org. GitHub Packages needs a token with the
`read:packages` scope even for public packages; with several feeds, bind the token to the SkyCD feed with package
source mapping rather than global credentials.

```powershell
dotnet nuget add source https://nuget.pkg.github.com/SkyCD/index.json --name skycd
dotnet add package SkyCD.Lookup.Twemoji --version 0.1.2
```

### From source

The build reads the upstream Iconify pack from a git submodule, so a plain clone is not enough:

```sh
git clone https://github.com/SkyCD/SkyCD.Lookup.Twemoji.git
cd SkyCD.Lookup.Twemoji
git submodule update --init --depth 1
dotnet restore --locked-mode
dotnet pack -c Release -o artifacts
dotnet nuget add source "$PWD/artifacts" --name skycd-lookup-twemoji
```

The submodule is a build-time prerequisite only. Applications that consume the built or published package do not need
it, nor any other part of this repository.

## Usage

`TwemojiAssetCatalog` answers two questions.

```csharp
using SkyCD.Lookup.Twemoji;

var globe = TwemojiAssetCatalog.FindByEmoji("🌐");
var satellite = TwemojiAssetCatalog.FindByName("satellite");
```

Each lookup returns an `IconifyBundle.Icon` when the pack contains the artwork, or `null` when it does not. The icon
carries the pack prefix, the artwork name, the SVG body and the intrinsic size:

```csharp
if (globe is { } icon)
{
    string svg = icon.Svg;     // the artwork as an SVG document
    string name = icon.Name;   // "globe-with-meridians"
}
```

What a caller needs to know:

- A miss returns `null`; neither method throws for an unknown emoji or name.
- `FindByEmoji` matches the exact rune sequence first, then retries with the emoji presentation selector U+FE0F
  removed, so `"🛰️"` and `"🛰"` find the same artwork, and joined sequences such as `"👩‍💻"` are found too.
- The two methods return equal values for the same artwork, and the first call loads and caches both the character
  map and the artwork.
- Rendering is the caller's job; this package only returns the icon. The Avalonia renderer retired in issue #4 has
  its successor in the [SkyCD.UI.Imaging](https://github.com/SkyCD/SkyCD.UI.Imaging) repository.

## Testing & Quality

The `Lookup package` workflow (`.github/workflows/ci.yml`) runs on pull requests and pushes to `main` on a single
`ubuntu-latest` runner with the .NET SDK version it pins, in this order:

```sh
git submodule update --init --depth 1
dotnet restore tests/SkyCD.Lookup.Twemoji.Tests --locked-mode
dotnet format --verify-no-changes --no-restore --verbosity minimal
dotnet format tests/SkyCD.Lookup.Twemoji.Tests/SkyCD.Lookup.Twemoji.Tests.csproj --verify-no-changes --no-restore --verbosity minimal
dotnet test tests/SkyCD.Lookup.Twemoji.Tests -c Release --no-restore
dotnet pack -c Release --no-restore -o artifacts
```

There is no solution file and no OS matrix, so the commands point at the root project and the test project. Both
commit a `packages.lock.json` and set `RestorePackagesWithLockFile`, which is why CI restores with `--locked-mode`.
The root project declares its own `TargetFramework` and `Nullable`, and its only package reference is
`IconifyBundle.Twemoji` 0.3.1 with the transitive `IconifyBundle` 0.3.1 in that lock file. Tests are xUnit
(`xunit` 2.9.3, `Microsoft.NET.Test.Sdk` 18.11.0): one theory over four emoji/name pairs and one fact for misses. On
a `v*` tag the workflow checks that the tag equals the project's `PackageVersion`, uploads the `.nupkg`, and a
publish job pushes it to the SkyCD feed.

## Contributing

- Report a bug at <https://github.com/SkyCD/SkyCD.Lookup.Twemoji/issues/new> with the package version, your OS, and a
  minimal repro; for symptoms inside the SkyCD application, file against <https://github.com/SkyCD/SkyCD/issues>.
- To fix something, open an issue first when none covers it, then branch from `main` as `<issue>-<short-slug>` and
  keep one issue per branch.
- Commit messages begin with the issue number in brackets, for example `[12] Cache the artwork map per pack`.
- Pull requests target `main`, start with `Fixes #<issue-number>: <issue title>`, and list the local commands you ran
  from Testing & Quality.
- Before committing, run `dotnet format --verify-no-changes` on the root project and on the test project, as CI does.
- New NuGet dependencies must pass the SkyCD license gate: permissive licenses only, with GPL, LGPL, AGPL, SSPL-1.0
  and CC-BY-NC rejected (<https://github.com/SkyCD/SkyCD/blob/main/docs/legal/dependency-policy.md>).

The code is MIT per `LICENSE`, packed as the combined expression `MIT AND CC-BY-4.0`; the artwork terms are below.

## Third-party licenses

| Component | Role here | License | Upstream |
| --- | --- | --- | --- |
| [Twemoji](https://github.com/twitter/twemoji) | the artwork the pack ships | CC BY 4.0 | twitter/twemoji |
| [Iconify icon-sets](https://github.com/iconify/icon-sets) | the `twemoji` collection: artwork data and the Unicode-to-name map | CC BY 4.0 | iconify/icon-sets |
| [IconifyBundle](https://github.com/Papyrine/IconifyBundle) | the runtime that reads the packed icons, and the pack carrying them | MIT for the runtime, CC BY 4.0 for the pack | Papyrine/IconifyBundle |

Icons are Twemoji artwork, copyright Twitter, under CC BY 4.0, which requires attribution: this README and the
`THIRD-PARTY-NOTICES.md` shipped in the package give it, and anyone redistributing the artwork carries the same
notice. Upstream licenses its code MIT and its graphics CC-BY 4.0; only the graphics and the derived map reach this
package. `iconify/icon-sets` has no repository-wide license, so the CC BY 4.0 strings come from that collection's own
`info.license` block and from each package manifest.
