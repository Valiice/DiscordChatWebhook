using DiscordChatWebhook.Core;
using Xunit;

namespace DiscordChatWebhook.Tests;

public class CoreTests
{
    private const string SearchPage = """
        <img src="https://lds-img.finalfantasyxiv.com/h/a/logo.png" width="130" height="14" alt="SQUARE ENIX">
        <img src="https://img2.finalfantasyxiv.com/f/cat.jpg?1" alt="Y&#39;shtola&#39;s Cat">
        <img src="https://img2.finalfantasyxiv.com/f/real.jpg?2" alt="Y&#39;shtola Rhul">
        """;

    [Fact]
    public void FindAvatarMatchesNameWithApostrophe() =>
        Assert.Equal("https://img2.finalfantasyxiv.com/f/real.jpg?2", Lodestone.FindAvatar(SearchPage, "Y'shtola Rhul"));

    [Fact]
    public void FindAvatarIgnoresPartialMatches() =>
        Assert.Null(Lodestone.FindAvatar(SearchPage, "Y'shtola"));

    [Theory]
    [InlineData("https://discord.com/api/webhooks/123/abc", true)]
    [InlineData("https://ptb.discord.com/api/webhooks/123/abc", true)]
    [InlineData("http://discord.com/api/webhooks/123/abc", false)]
    [InlineData("https://evildiscord.com/api/webhooks/123/abc", false)]
    [InlineData("https://discord.com/channels/123", false)]
    [InlineData("https://discord.com/api/web", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void WebhookUrlIsValid(string? url, bool expected) =>
        Assert.Equal(expected, WebhookUrl.IsValid(url));

    [Fact]
    public void EscapeMarkdownBreaksMaskedLinksAndFormatting() =>
        Assert.Equal(@"\[free gil\](http://bad.site) \*\*hi\*\*", ChatText.EscapeMarkdown("[free gil](http://bad.site) **hi**"));

    [Theory]
    [InlineData("Duty Finder", "", "Duty Finder")]
    [InlineData("Some One", "Gilgamesh", "Some One @ Gilgamesh")]
    public void AuthorOmitsMissingWorld(string name, string world, string expected) =>
        Assert.Equal(expected, ChatText.Author(name, world));

    [Theory]
    [InlineData("123456789012345678", "<@123456789012345678>")]
    [InlineData("everyone", null)]
    [InlineData("1234", null)]
    [InlineData("", null)]
    public void MentionNeedsANumericUserId(string userId, string? expected) =>
        Assert.Equal(expected, ChatText.Mention(userId));

    [Theory]
    [InlineData("Some One@Gilgamesh", "Some One", "Gilgamesh")]
    [InlineData("Some One", "Some One", "")]
    public void SplitNameAtWorld(string text, string name, string world) =>
        Assert.Equal((name, world), ChatText.SplitNameAtWorld(text));
}
