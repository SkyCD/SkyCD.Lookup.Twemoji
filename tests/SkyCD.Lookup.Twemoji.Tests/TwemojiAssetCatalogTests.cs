using Xunit;

namespace SkyCD.Lookup.Twemoji.Tests;

public sealed class TwemojiAssetCatalogTests
{
    [Theory]
    [InlineData("🌐", "globe-with-meridians")]
    [InlineData("🛰️", "satellite")]
    [InlineData("🛰", "satellite")]
    [InlineData("👩‍💻", "woman-technologist")]
    public void FindsTheSameArtworkByEmojiAndName(string emoji, string name)
    {
        var artwork = TwemojiAssetCatalog.FindByEmoji(emoji);

        Assert.NotNull(artwork);
        Assert.Equal(name, artwork.Value.Name);
        Assert.Equal(artwork, TwemojiAssetCatalog.FindByName(name));
    }

    [Fact]
    public void ReturnsNullForUnknownEmojiAndNames()
    {
        Assert.Null(TwemojiAssetCatalog.FindByEmoji("unknown"));
        Assert.Null(TwemojiAssetCatalog.FindByName("unknown-twemoji-name"));
    }
}
