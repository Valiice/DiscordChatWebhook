namespace DiscordChatWebhook.Core;

public static class WebhookUrl
{
    public static bool IsValid(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && uri.Scheme == Uri.UriSchemeHttps
        && (uri.Host == "discord.com" || uri.Host.EndsWith(".discord.com", StringComparison.Ordinal))
        && uri.AbsolutePath.StartsWith("/api/webhooks/", StringComparison.Ordinal);
}
