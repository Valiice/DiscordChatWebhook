using System.Net;
using System.Text.RegularExpressions;

namespace DiscordChatWebhook.Core;

public static partial class Lodestone
{
    public static string SearchUrl(string name, string world) =>
        $"https://na.finalfantasyxiv.com/lodestone/character/?q={Uri.EscapeDataString(name)}&worldname={Uri.EscapeDataString(world)}";

    public static string? FindAvatar(string html, string name) =>
        AvatarPattern().Matches(html)
            .FirstOrDefault(match => string.Equals(WebUtility.HtmlDecode(match.Groups[2].Value), name, StringComparison.OrdinalIgnoreCase))
            ?.Groups[1].Value;

    [GeneratedRegex(@"<img src=""([^""]+)""[^>]*alt=""([^""]+)""", RegexOptions.IgnoreCase)]
    private static partial Regex AvatarPattern();
}
