using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility;

namespace DiscordChatWebhook.Windows;

internal static class Theme
{
    public static readonly Vector4 Muted = new(0.56f, 0.59f, 0.66f, 1f);
    public static readonly Vector4 Amber = new(0.98f, 0.69f, 0.28f, 1f);
    public static readonly Vector4 Red = new(0.96f, 0.39f, 0.39f, 1f);
    public static readonly Vector4 Green = new(0.42f, 0.83f, 0.56f, 1f);

    private static readonly Vector4 Background = new(0.08f, 0.09f, 0.12f, 0.95f);
    private static readonly Vector4 Track = new(1f, 1f, 1f, 0.08f);
    private static readonly Vector4 Hover = new(1f, 1f, 1f, 0.16f);
    private static readonly Vector4 Pressed = new(1f, 1f, 1f, 0.24f);

    private static readonly Vector4 Support = new(1.0f, 0.35f, 0.35f, 0.9f);
    private static readonly Vector4 SupportActive = new(1.0f, 0.25f, 0.25f, 1.0f);
    private static readonly Vector4 SupportHovered = new(1.0f, 0.35f, 0.35f, 0.75f);

    private static readonly (ImGuiCol Target, Vector4 Color)[] Colors =
    [
        (ImGuiCol.WindowBg, Background),
        (ImGuiCol.CheckMark, Amber),
        (ImGuiCol.FrameBg, Track), (ImGuiCol.FrameBgHovered, Hover), (ImGuiCol.FrameBgActive, Pressed),
        (ImGuiCol.Button, Track), (ImGuiCol.ButtonHovered, Hover), (ImGuiCol.ButtonActive, Pressed),
        (ImGuiCol.Header, Track), (ImGuiCol.HeaderHovered, Hover), (ImGuiCol.HeaderActive, Pressed),
    ];

    public static void Push()
    {
        var scale = ImGuiHelpers.GlobalScale;
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 10 * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(14, 12) * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        foreach (var (target, color) in Colors)
            ImGui.PushStyleColor(target, color);
    }

    public static void Pop()
    {
        ImGui.PopStyleColor(Colors.Length);
        ImGui.PopStyleVar(3);
    }

    public static bool SupportButton() =>
        ImGuiComponents.IconButtonWithText(FontAwesomeIcon.Coffee, "Support", Support, SupportActive, SupportHovered);

    public static void Gap() => ImGui.Dummy(new Vector2(0, 4 * ImGuiHelpers.GlobalScale));

    public static bool HeaderButton(FontAwesomeIcon icon, string hint)
    {
        ImGui.PushFont(UiBuilder.IconFont);
        ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
        ImGui.PushStyleColor(ImGuiCol.Text, Muted);
        var clicked = ImGui.SmallButton(icon.ToIconString());
        ImGui.PopStyleColor(2);
        ImGui.PopFont();
        if (ImGui.IsItemHovered())
            ImGui.SetTooltip(hint);
        return clicked;
    }
}
