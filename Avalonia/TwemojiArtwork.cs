using System;
using System.Xml.Linq;
using Avalonia.Media;
using IconifyBundle;

namespace SkyCD.Lookup.Twemoji.Avalonia;

/// <summary>Compatibility entry point for callers of the original renderer API.</summary>
[Obsolete("Use ArtworkRenderer instead.")]
public static class TwemojiArtwork
{
    /// <inheritdoc cref="ArtworkRenderer.Render(Icon)"/>
    public static IImage Render(Icon icon) => ArtworkRenderer.Render(icon);

    /// <inheritdoc cref="ArtworkRenderer.Render(string, Func{Icon})"/>
    public static IImage Render(string name, Func<Icon> load) => ArtworkRenderer.Render(name, load);

    /// <inheritdoc cref="ArtworkRenderer.CreateDrawing"/>
    public static DrawingImage CreateDrawing(XElement svg, double width, double height, string iconName) =>
        ArtworkRenderer.CreateDrawing(svg, width, height, iconName);
}
