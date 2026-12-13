# SkyCD.Lookup.Twemoji

Look up Twemoji artwork by a Unicode emoji sequence or an Iconify name in .NET 10.

```csharp
using SkyCD.Lookup.Twemoji;

var globe = TwemojiAssetCatalog.FindByEmoji("🌐");
var satellite = TwemojiAssetCatalog.FindByName("satellite");
```

Lookups return an IconifyBundle `Icon` when the pack contains the artwork, or `null` otherwise.

Build from a checkout with the Iconify submodule initialized:

```sh
git submodule update --init --depth 1
dotnet build
```

The build extracts the upstream `chars` object into an embedded resource. Applications consuming the NuGet package need only the package and its NuGet dependencies.

## Rendering in Avalonia

Use [SkyCD.Avalonia.Imaging](https://github.com/SkyCD/SkyCD.Avalonia.Imaging)
to turn an icon's SVG into an Avalonia image:

```csharp
using SkyCD.Imaging;
using SkyCD.Lookup.Twemoji;

image.Source = TwemojiAssetCatalog.FindByEmoji("🌐") is { } icon
    ? ArtworkRenderer.GetOrLoad(icon.Prefix, icon.Name, () => ArtworkRenderer.LoadSvg(icon.Svg))
    : null;
```
