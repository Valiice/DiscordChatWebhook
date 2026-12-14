using System.Text.Json;
using Dalamud.Plugin.Ipc;
using DiscordChatWebhook.Services;

namespace DiscordChatWebhook;

// DalamudMCP calls these as {plugin}.MCP.{method}, on the framework thread. Dev builds only.
public sealed class DevBridge : IDisposable
{
    private static readonly JsonSerializerOptions Json = new() { IncludeFields = true };

    private readonly ICallGateProvider<string>? state;
    private readonly ICallGateProvider<string, string>? run;

    public DevBridge(string name, Func<object> readState, IReadOnlyDictionary<string, Action> actions)
    {
        if (!Service.Interface.IsDev)
            return;

        this.state = Service.Interface.GetIpcProvider<string>($"{name}.MCP.GetState");
        this.state.RegisterFunc(() => JsonSerializer.Serialize(readState(), Json));
        this.run = Service.Interface.GetIpcProvider<string, string>($"{name}.MCP.Run");
        this.run.RegisterFunc(action => Run(actions, action));
    }

    public void Dispose()
    {
        this.run?.UnregisterFunc();
        this.state?.UnregisterFunc();
    }

    private static string Run(IReadOnlyDictionary<string, Action> actions, string action)
    {
        if (!actions.TryGetValue(action, out var handler))
            return $"unknown action '{action}'; known: {string.Join(", ", actions.Keys)}";

        handler();
        return "ok";
    }
}
