using Dalamud.Game.Chat;
using Dalamud.Game.Command;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Game.Text.SeStringHandling.Payloads;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using DiscordChatWebhook.Core;
using DiscordChatWebhook.Discord;
using DiscordChatWebhook.Services;
using DiscordChatWebhook.Windows;
using Lumina.Excel.Sheets;

namespace DiscordChatWebhook;

public sealed class Plugin : IDalamudPlugin
{
    private const string CommandName = "/dcw";
    private const int ChannelMask = 0x7F;

    private readonly WindowSystem windowSystem = new("DiscordChatWebhook");
    private readonly Configuration configuration;
    private readonly MainWindow mainWindow;
    private readonly WebhookSender sender;

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        pluginInterface.Create<Service>();
        this.configuration = Configuration.Load(pluginInterface);
        this.sender = new WebhookSender(this.configuration);
        this.mainWindow = new MainWindow(this.configuration);
        this.windowSystem.AddWindow(this.mainWindow);

        // Dalamud never calls Dispose on a plugin whose ctor threw, so tear down ourselves.
        try
        {
            pluginInterface.UiBuilder.Draw += this.windowSystem.Draw;
            pluginInterface.UiBuilder.OpenMainUi += this.OpenMain;
            pluginInterface.UiBuilder.OpenConfigUi += this.OpenMain;
            Service.Chat.ChatMessage += this.OnChatMessage;
            Service.ClientState.CfPop += this.OnDutyPop;
            Service.CommandManager.AddHandler(CommandName, new CommandInfo((_, _) => this.mainWindow.Toggle())
            {
                HelpMessage = "Show or hide the Discord Chat Webhook settings.",
            });
        }
        catch
        {
            this.Teardown();
            throw;
        }
    }

    public void Dispose() => this.Teardown();

    private static (string Name, string World) ResolveSender(SeString sender)
    {
        if (sender.Payloads.OfType<PlayerPayload>().FirstOrDefault() is { } player)
            return (player.PlayerName, player.World.Value.Name.ToString());

        var text = sender.TextValue;
        var self = Service.PlayerState;
        var isSelf = self.IsLoaded && (text.Length == 0 || text.Contains(self.CharacterName, StringComparison.Ordinal));
        return isSelf
            ? (self.CharacterName, self.HomeWorld.Value.Name.ToString())
            : ChatText.SplitNameAtWorld(text);
    }

    private void Teardown()
    {
        Service.CommandManager.RemoveHandler(CommandName);
        Service.ClientState.CfPop -= this.OnDutyPop;
        Service.Chat.ChatMessage -= this.OnChatMessage;
        Service.Interface.UiBuilder.OpenConfigUi -= this.OpenMain;
        Service.Interface.UiBuilder.OpenMainUi -= this.OpenMain;
        Service.Interface.UiBuilder.Draw -= this.windowSystem.Draw;
        this.windowSystem.RemoveAllWindows();
        this.sender.Dispose();
        this.configuration.Save();
    }

    private void OpenMain() => this.mainWindow.IsOpen = true;

    private void OnDutyPop(ContentFinderCondition duty)
    {
        if (!this.configuration.Enabled || !this.configuration.DutyFinderNotify)
            return;

        var name = ChatText.EscapeMarkdown(duty.Name.ExtractText());
        this.sender.Enqueue(new ChatMessage("Duty Finder", string.Empty, $"**{name}** is ready! Commencing...", XivChatType.Notice, DateTimeOffset.UtcNow, Mention: true));
    }

    private void OnChatMessage(IHandleableChatMessage chat)
    {
        var channel = (int)chat.LogKind & ChannelMask;
        if (!this.configuration.Enabled || !this.configuration.AllowedChatTypes.Contains(channel))
            return;

        var (name, world) = ResolveSender(chat.Sender);
        this.sender.Enqueue(new ChatMessage(name, world, ChatText.EscapeMarkdown(chat.Message.TextValue), (XivChatType)channel, DateTimeOffset.UtcNow));
    }
}
