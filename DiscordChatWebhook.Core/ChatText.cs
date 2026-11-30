using System.Text.RegularExpressions;

namespace DiscordChatWebhook.Core;

public static partial class ChatText
{
    public static string EscapeMarkdown(string text) => Markdown().Replace(text, @"\$0");

    public static string Author(string name, string world) => world.Length > 0 ? $"{name} @ {world}" : name;

    public static string? Mention(string userId) =>
        userId.Length is >= 15 and <= 20 && userId.All(char.IsAsciiDigit) ? $"<@{userId}>" : null;

    public static (string Name, string World) SplitNameAtWorld(string text) =>
        text.Split('@', 2) is [var name, var world] ? (name, world) : (text, string.Empty);

    [GeneratedRegex(@"[\\*_~`|\[\]]")]
    private static partial Regex Markdown();
}
