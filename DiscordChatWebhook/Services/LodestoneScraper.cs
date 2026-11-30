using System.Collections.Concurrent;
using DiscordChatWebhook.Core;

namespace DiscordChatWebhook.Services;

internal sealed class LodestoneScraper : IDisposable
{
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36";

    private static readonly TimeSpan FoundTtl = TimeSpan.FromHours(24);
    private static readonly TimeSpan MissingTtl = TimeSpan.FromMinutes(15);

    private readonly HttpClient http = new() { Timeout = TimeSpan.FromSeconds(5) };
    private readonly ConcurrentDictionary<(string Name, string World), (string? Url, DateTime ExpiresAt)> cache = new();

    public LodestoneScraper() => this.http.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);

    public void Dispose() => this.http.Dispose();

    public async Task<string?> GetAvatarAsync(string name, string world, CancellationToken cancel)
    {
        if (name.Length == 0 || world.Length == 0)
            return null;

        var key = (name, world);
        if (this.cache.TryGetValue(key, out var cached) && DateTime.UtcNow < cached.ExpiresAt)
            return cached.Url;

        var url = await this.FetchAvatarAsync(name, world, cancel);
        this.cache[key] = (url, DateTime.UtcNow + (url is null ? MissingTtl : FoundTtl));
        return url;
    }

    private async Task<string?> FetchAvatarAsync(string name, string world, CancellationToken cancel)
    {
        try
        {
            return Lodestone.FindAvatar(await this.http.GetStringAsync(Lodestone.SearchUrl(name, world), cancel), name);
        }
        catch (Exception ex) when (!cancel.IsCancellationRequested)
        {
            Service.Logger.Warning($"Lodestone lookup failed for {name}@{world}: {ex.Message}");
            return null;
        }
    }
}
