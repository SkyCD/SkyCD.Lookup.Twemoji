using Avalonia;
using Avalonia.Media;
using Avalonia.Svg.Skia;
using IconifyBundle;
using Xunit;

namespace SkyCD.Lookup.Twemoji.Avalonia.Tests;

public sealed class ArtworkRendererTests
{
    static ArtworkRendererTests()
    {
        var builder = AppBuilder.Configure<Application>()
            .UseStandardRuntimePlatformSubsystem()
            .UseSkia();
        builder.RuntimePlatformServicesInitializer?.Invoke();
        builder.RenderingSubsystemInitializer?.Invoke();
    }

    [Fact]
    public void FlatArtworkPreservesCanvasAndPaintOrder()
    {
        var icon = new Icon("twemoji", "flat-test", """
            <path fill="#123456" d="M1 1h6v6z"/>
            <circle fill="#5dadec" cx="18" cy="18" r="9"/>
            <ellipse fill="#dd2e44" cx="10" cy="20" rx="4" ry="6"/>
            """, 36, 40);

        var image = Assert.IsType<DrawingImage>(ArtworkRenderer.Render(icon));
        var drawing = Assert.IsType<DrawingGroup>(image.Drawing);

        Assert.Equal(new Size(36, 40), image.Size);
        Assert.Collection(drawing.Children,
            layer => AssertFill(layer, Colors.Transparent),
            layer => AssertFill(layer, Color.Parse("#123456")),
            layer => AssertFill(layer, Color.Parse("#5dadec")),
            layer => AssertFill(layer, Color.Parse("#dd2e44")));
    }

    [Fact]
    public void CatalogAndNamedLoaderShareTheCachedImage()
    {
        var icon = TwemojiAssetCatalog.FindByEmoji("🌐")!.Value;
        var loadCount = 0;
        var image = ArtworkRenderer.Render(icon.Name, () =>
        {
            loadCount++;
            return icon;
        });

        Assert.IsType<DrawingImage>(image);
        Assert.Same(image, ArtworkRenderer.Render(icon));
#pragma warning disable CS0618
        Assert.Same(image, TwemojiArtwork.Render(icon));
#pragma warning restore CS0618
        Assert.Same(image, ArtworkRenderer.Render(icon.Name, () => throw new System.InvalidOperationException()));
        Assert.Equal(1, loadCount);
    }

    [Theory]
    [InlineData("group", """<g><path fill="#5dadec" d="M1 1h6v6z"/></g>""")]
    [InlineData("stroke", """<path fill="#5dadec" stroke="#dd2e44" d="M1 1h6v6z"/>""")]
    [InlineData("transform", """<circle fill="#5dadec" cx="9" cy="9" r="4" transform="translate(2 2)"/>""")]
    [InlineData("rect", """<rect fill="#5dadec" width="6" height="6"/>""")]
    public void ComplexArtworkUsesCachedSvgFallback(string name, string body)
    {
        var icon = new Icon("twemoji", $"fallback-{name}", body, 36, 36);
        var image = Assert.IsType<SvgImage>(ArtworkRenderer.Render(icon));

        Assert.NotNull(image.Source);
        Assert.Equal(new Size(36, 36), image.Size);
        Assert.Same(image, ArtworkRenderer.Render(icon));
    }

    private static void AssertFill(Drawing layer, Color color)
    {
        var geometry = Assert.IsType<GeometryDrawing>(layer);
        var brush = Assert.IsAssignableFrom<ISolidColorBrush>(geometry.Brush);
        Assert.Equal(color, brush.Color);
    }
}
