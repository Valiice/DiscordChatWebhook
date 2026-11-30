using System.Threading.Channels;
using Discord;
using Discord.Webhook;
using DiscordChatWebhook.Core;
using DiscordChatWebhook.Services;

namespace DiscordChatWebhook.Discord;

internal sealed class WebhookSender : IDisposable
{
    private const string Username = "FFXIV Chat";
    private const int MaxQueued = 100;
    private const int MaxEmbedsPerSend = 10;

    // Discord rejects more than 6000 characters per message; the rest is headroom for names and footers.
    private const int MaxCharsPerSend = 4000;

    private static readonly AllowedMentions UserMentions = new(AllowedMentionTypes.Users);
    private static readonly TimeSpan SendInterval = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan[] RetryDelays = [TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2)];

    private readonly Configuration config;
    private readonly Channel<ChatMessage> queue = Channel.CreateBounded<ChatMessage>(
        new BoundedChannelOptions(MaxQueued) { FullMode = BoundedChannelFullMode.DropOldest, SingleReader = true });

    private readonly CancellationTokenSource cts = new();
    private readonly LodestoneScraper scraper = new();
    private readonly Task worker;

    private DiscordWebhookClient? client;
    private string clientUrl = string.Empty;
    private bool errorReported;

    public WebhookSender(Configuration config)
    {
        this.config = config;
        this.worker = Task.Run(this.RunAsync);
    }

    public static async Task SendTestAsync(string url)
    {
        using var client = new DiscordWebhookClient(url);
        await client.SendMessageAsync(embeds: [ChatEmbed.Test()], username: Username);
    }

    public void Enqueue(ChatMessage message) => this.queue.Writer.TryWrite(message);

    public void Dispose()
    {
        this.cts.Cancel();
        this.worker.Wait(TimeSpan.FromSeconds(1));
        this.client?.Dispose();
        this.scraper.Dispose();
        this.cts.Dispose();
    }

    private async Task RunAsync()
    {
        var cancel = this.cts.Token;
        try
        {
            while (await this.queue.Reader.WaitToReadAsync(cancel))
            {
                var batch = this.TakeBatch();
                var url = this.config.WebhookUrl;
                if (!WebhookUrl.IsValid(url))
                    continue;

                await this.SendBatchAsync(url, batch, cancel);
                await Task.Delay(SendInterval, cancel);
            }
        }
        catch (Exception) when (cancel.IsCancellationRequested)
        {
        }
    }

    private List<ChatMessage> TakeBatch()
    {
        var batch = new List<ChatMessage>(MaxEmbedsPerSend);
        var chars = 0;
        while (batch.Count < MaxEmbedsPerSend
            && this.queue.Reader.TryPeek(out var next)
            && (batch.Count == 0 || chars + next.Content.Length <= MaxCharsPerSend)
            && this.queue.Reader.TryRead(out next))
        {
            batch.Add(next);
            chars += next.Content.Length;
        }

        return batch;
    }

    private async Task SendBatchAsync(string url, List<ChatMessage> batch, CancellationToken cancel)
    {
        try
        {
            var embeds = new List<Embed>(batch.Count);
            foreach (var message in batch)
                embeds.Add(ChatEmbed.Build(message, await this.scraper.GetAvatarAsync(message.Sender, message.World, cancel)));

            var mention = batch.Any(message => message.Mention) ? ChatText.Mention(this.config.DiscordUserId) : null;
            await this.SendWithRetryAsync(url, mention, embeds, cancel);
            this.errorReported = false;
        }
        catch (Exception ex) when (!cancel.IsCancellationRequested)
        {
            Service.Logger.Error(ex, "Failed to send to Discord.");
            if (!this.errorReported)
                Service.Chat.PrintError($"[Discord Chat Webhook] Sending failed, check the webhook URL in /dcw: {ex.Message}");
            this.errorReported = true;
        }
    }

    private async Task SendWithRetryAsync(string url, string? mention, List<Embed> embeds, CancellationToken cancel)
    {
        var options = new RequestOptions { CancelToken = cancel };
        for (var attempt = 0; ; attempt++)
        {
            try
            {
                await this.ClientFor(url).SendMessageAsync(mention, embeds: embeds, username: Username, options: options, allowedMentions: UserMentions);
                return;
            }
            catch (Exception ex) when (attempt < RetryDelays.Length && !cancel.IsCancellationRequested)
            {
                Service.Logger.Warning($"Send attempt {attempt + 1} failed: {ex.Message}");
                await Task.Delay(RetryDelays[attempt], cancel);
            }
        }
    }

    private DiscordWebhookClient ClientFor(string url)
    {
        if (this.client is null || this.clientUrl != url)
        {
            this.client?.Dispose();
            this.client = new DiscordWebhookClient(url);
            this.clientUrl = url;
        }

        return this.client;
    }
}
