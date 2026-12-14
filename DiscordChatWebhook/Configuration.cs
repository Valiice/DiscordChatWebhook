using Dalamud.Configuration;
using Dalamud.Plugin;
using DiscordChatWebhook.Services;

namespace DiscordChatWebhook;

public class Configuration : IPluginConfiguration
{
    public int Version { get; set; }

    public bool Enabled { get; set; } = true;

    public bool DutyFinderNotify { get; set; } = true;

    public string WebhookUrl { get; set; } = string.Empty;

    public string DiscordUserId { get; set; } = string.Empty;

    public HashSet<int> AllowedChatTypes { get; set; } = [];

    public string? LastSeenVersion { get; set; }

    public bool DiscordNoticeDismissed { get; set; }

    public bool ShowHeaderLinks { get; set; } = true;

    public static Configuration Load(IDalamudPluginInterface pluginInterface) =>
        pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();

    public void Save() => Service.Interface.SavePluginConfig(this);
}
