using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.Text;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using Dalamud.Interface.Windowing;
using Dalamud.Utility;
using DiscordChatWebhook.Core;
using DiscordChatWebhook.Discord;
using DiscordChatWebhook.Services;

namespace DiscordChatWebhook.Windows;

internal sealed class MainWindow : Window
{
    private static readonly ChannelGroup[] Groups =
    [
        new("Basic", 2, [new("Say", XivChatType.Say), new("Shout", XivChatType.Shout), new("Yell", XivChatType.Yell), new("Echo", XivChatType.Echo)]),
        new("Group", 2, [new("Party", XivChatType.Party), new("Cross-world Party", XivChatType.CrossParty), new("Alliance", XivChatType.Alliance), new("Free Company", XivChatType.FreeCompany)]),
        new("Tells", 2, [new("Incoming", XivChatType.TellIncoming), new("Outgoing", XivChatType.TellOutgoing)]),
        new("Networks", 2, [new("Novice Network", XivChatType.NoviceNetwork)]),
        new("Linkshells", 4, Numbered(XivChatType.Ls1, XivChatType.Ls2, XivChatType.Ls3, XivChatType.Ls4, XivChatType.Ls5, XivChatType.Ls6, XivChatType.Ls7, XivChatType.Ls8)),
        new("Cross-world Linkshells", 4, Numbered(XivChatType.CrossLinkShell1, XivChatType.CrossLinkShell2, XivChatType.CrossLinkShell3, XivChatType.CrossLinkShell4, XivChatType.CrossLinkShell5, XivChatType.CrossLinkShell6, XivChatType.CrossLinkShell7, XivChatType.CrossLinkShell8)),
    ];

    private const string GuideLink = "https://github.com/Valiice/DiscordChatWebhook#creating-a-discord-webhook";

    private static readonly string Title = "Discord Chat Webhook".ToUpperInvariant();
    private static readonly string GuideIcon = FontAwesomeIcon.QuestionCircle.ToIconString();

    private readonly Configuration config;
    private bool urlValid;
    private bool showSettings;

    public MainWindow(Configuration config)
        : base("Discord Chat Webhook###DiscordChatWebhookMain", Theme.CardFlags & ~ImGuiWindowFlags.AlwaysAutoResize)
    {
        this.config = config;
        this.urlValid = WebhookUrl.IsValid(config.WebhookUrl);
        this.Size = new Vector2(460, 520);
        this.SizeCondition = ImGuiCond.FirstUseEver;
        this.SizeConstraints = new WindowSizeConstraints { MinimumSize = new Vector2(440, 300), MaximumSize = new Vector2(float.MaxValue) };
    }

    public override void OnClose() => this.config.Save();

    public override void PreDraw() => Theme.PushWindow();

    public override void PostDraw() => Theme.PopWindow();

    public override void Draw()
    {
        var open = this.IsOpen;
        if (Theme.Header(Title, ref open, "Hide. /dcw brings it back.", this.config.ShowHeaderLinks))
            this.showSettings = !this.showSettings;
        this.IsOpen = open;

        using var colors = Theme.ControlColors();
        using var style = Theme.ControlStyle();
        if (this.showSettings)
            this.DrawSettings();

        if (!this.config.DiscordNoticeDismissed)
        {
            DiscordNotice.Draw(
                this.config,
                "We now have a Discord!",
                "Help, ideas and release news for all of Vali's plugins.",
                "Join",
                ImGui.GetContentRegionAvail().X,
                markNew: false);
        }

        this.DrawStatus();
        Theme.Gap();
        this.Toggle("Relay chat to Discord", this.config.Enabled, on => this.config.Enabled = on);
        this.Toggle("Announce Duty Finder pops", this.config.DutyFinderNotify, on => this.config.DutyFinderNotify = on);
        Theme.Gap();
        this.DrawWebhook();
        Theme.Gap();
        this.DrawMention();
        Theme.Gap();
        this.DrawChannels();
    }

    private static Channel[] Numbered(params XivChatType[] types) => [.. types.Select((type, i) => new Channel($"{i + 1}", type))];

    private static async Task SendTestAsync(string url)
    {
        try
        {
            await WebhookSender.SendTestAsync(url);
            Service.Chat.Print("[Discord Chat Webhook] Test message sent.");
        }
        catch (Exception ex)
        {
            Service.Chat.PrintError($"[Discord Chat Webhook] Test failed: {ex.Message}");
        }
    }

    private void DrawSettings()
    {
        var links = this.config.ShowHeaderLinks;
        if (ImGui.Checkbox("Show Support and Discord buttons", ref links))
        {
            this.config.ShowHeaderLinks = links;
            this.config.Save();
        }

        ImGui.Separator();
    }

    private void DrawStatus()
    {
        var (color, status) = this.urlValid
            ? this.config.Enabled ? (Theme.Green, "relaying") : (Theme.Amber, "paused")
            : (Theme.Red, this.config.WebhookUrl.Length == 0 ? "no webhook" : "invalid webhook");
        Theme.Pill(status, color);
    }

    private void DrawWebhook()
    {
        var style = ImGui.GetStyle();
        var url = this.config.WebhookUrl;
        ImGui.TextColored(Theme.Muted, "WEBHOOK URL");
        ImGui.SameLine();
        if (Theme.HeaderButton(GuideIcon, "How to create a Discord webhook"))
            Util.OpenLink(GuideLink);
        ImGui.SetNextItemWidth(-(ImGui.CalcTextSize("Test").X + (style.FramePadding.X * 2) + style.ItemSpacing.X));
        if (this.TextField("##webhookurl", "https://discord.com/api/webhooks/...", ref url, 200))
        {
            this.config.WebhookUrl = url;
            this.urlValid = WebhookUrl.IsValid(url);
        }

        ImGui.SameLine();
        using (ImRaii.Disabled(!this.urlValid))
        {
            if (ImGui.Button("Test"))
                _ = Task.Run(() => SendTestAsync(url));
        }

        if (url.Length > 0 && !this.urlValid)
            ImGui.TextColoredWrapped(Theme.Red, "This is not a Discord webhook URL. In Discord: channel settings, Integrations, Webhooks, Copy Webhook URL.");
    }

    private void DrawMention()
    {
        var userId = this.config.DiscordUserId;
        ImGui.TextColored(Theme.Muted, "MENTION ON DUTY POP");
        ImGui.SetNextItemWidth(-1);
        if (this.TextField("##userid", "Your Discord user ID (optional)", ref userId, 20, ImGuiInputTextFlags.CharsDecimal))
            this.config.DiscordUserId = userId;
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip($"Duty Finder pops then ping you in Discord.{Environment.NewLine}To get the ID: Discord settings, Advanced, turn on Developer Mode, then right-click your name and Copy User ID.");

        if (userId.Length > 0 && ChatText.Mention(userId) is null)
            ImGui.TextColoredWrapped(Theme.Red, "A Discord user ID is 15 to 20 digits.");
    }

    private bool TextField(string id, string hint, ref string value, int maxLength, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None)
    {
        var changed = ImGui.InputTextWithHint(id, hint, ref value, maxLength, flags);
        value = value.Trim();
        if (ImGui.IsItemDeactivatedAfterEdit())
            this.config.Save();
        return changed;
    }

    private void DrawChannels()
    {
        ImGui.TextColored(Theme.Muted, "CHANNELS TO RELAY");
        using var colors = ImRaii.PushColor(ImGuiCol.Header, Theme.Track)
            .Push(ImGuiCol.HeaderHovered, Theme.Hover)
            .Push(ImGuiCol.HeaderActive, Theme.Pressed)
            .Push(ImGuiCol.ScrollbarBg, Vector4.Zero)
            .Push(ImGuiCol.ScrollbarGrab, Theme.Track)
            .Push(ImGuiCol.ScrollbarGrabHovered, Theme.Hover);
        using var channels = ImRaii.Child("channels");
        if (!channels)
            return;

        foreach (var group in Groups)
            this.DrawGroup(group);
    }

    private void DrawGroup(ChannelGroup group)
    {
        if (!ImGui.CollapsingHeader(group.Name, ImGuiTreeNodeFlags.DefaultOpen))
            return;

        var columnWidth = ImGui.GetContentRegionAvail().X / group.Columns;
        for (var i = 0; i < group.Channels.Length; i++)
        {
            var channel = group.Channels[i];
            var column = i % group.Columns;
            if (column != 0)
                ImGui.SameLine(columnWidth * column);

            var id = (int)channel.Type;
            this.Toggle(channel.Id, this.config.AllowedChatTypes.Contains(id), on => _ = on ? this.config.AllowedChatTypes.Add(id) : this.config.AllowedChatTypes.Remove(id));
        }
    }

    private void Toggle(string label, bool value, Action<bool> set)
    {
        if (!ImGui.Checkbox(label, ref value))
            return;

        set(value);
        this.config.Save();
    }

    private readonly record struct Channel(string Label, XivChatType Type)
    {
        public string Id { get; } = $"{Label}##{(int)Type}";
    }

    private sealed record ChannelGroup(string Name, int Columns, Channel[] Channels);
}
