using Dalamud.Game.Text;
using Discord;
using DiscordChatWebhook.Core;

namespace DiscordChatWebhook.Discord;

internal readonly record struct ChatMessage(string Sender, string World, string Content, XivChatType Type, DateTimeOffset Time, bool Mention = false);

internal static class ChatEmbed
{
    private const string SilhouetteAvatarUrl = "https://img2.finalfantasyxiv.com/h/e/erPIM9iFmQ90lD179r_s8f65kM.jpg";

    public static Embed Build(ChatMessage message, string? avatarUrl)
    {
        var (color, emoji, label) = Style(message.Type);
        var author = ChatText.Author(message.Sender, message.World);
        return new EmbedBuilder()
            .WithAuthor(message.Type == XivChatType.TellOutgoing ? $"You → {author}" : author, iconUrl: avatarUrl ?? SilhouetteAvatarUrl)
            .WithDescription(message.Content)
            .WithColor(color)
            .WithFooter($"{emoji}  {label}")
            .WithTimestamp(message.Time)
            .Build();
    }

    public static Embed Test() => new EmbedBuilder()
        .WithDescription("Webhook connection successful!")
        .WithColor(0x2ECC71)
        .WithCurrentTimestamp()
        .Build();

    private static (uint Color, string Emoji, string Label) Style(XivChatType type) => type switch
    {
        XivChatType.TellIncoming => (0xFF7EB9, "📨", "Tell Incoming"),
        XivChatType.TellOutgoing => (0xFF7EB9, "📤", "Tell Outgoing"),
        XivChatType.Party => (0x66CCFF, "🛡️", "Party"),
        XivChatType.CrossParty => (0x66CCFF, "⚔️", "Cross-World Party"),
        XivChatType.Alliance => (0xFF7F00, "🚩", "Alliance"),
        XivChatType.FreeCompany => (0xADD8E6, "🏠", "Free Company"),
        XivChatType.Say => (0xFFFFFF, "💬", "Say"),
        XivChatType.Yell => (0xFFFF00, "📢", "Yell"),
        XivChatType.Shout => (0xFFA07A, "🔥", "Shout"),
        XivChatType.NoviceNetwork => (0x2B922F, "🌱", "Novice Network"),
        >= XivChatType.Ls1 and <= XivChatType.Ls8 => (0x98FB98, "🟢", $"Linkshell {type - XivChatType.Ls1 + 1}"),
        XivChatType.CrossLinkShell1 => (0xD7FF00, "🌐", "CWLS 1"),
        >= XivChatType.CrossLinkShell2 and <= XivChatType.CrossLinkShell8 => (0xD7FF00, "🌐", $"CWLS {type - XivChatType.CrossLinkShell2 + 2}"),
        _ => (0x95A5A6, "📝", type.ToString()),
    };
}
