using System;
using BepInEx.Configuration;
using HarmonyLib;
using RunicSigns.Core;
using UnityEngine;

namespace RunicSigns.Runtime;

internal static class SignPlacement
{
    private static ConfigEntry<float> _scale;
    private static ConfigEntry<KeyboardShortcut> _larger, _smaller;
    private static readonly Func<Player, bool> TakeInput = AccessTools.MethodDelegate<Func<Player, bool>>(
        AccessTools.Method(typeof(Player), "TakeInput"));
    private static int _inputFrame = -1;

    internal static void Bind(ConfigFile config)
    {
        _scale = config.Bind("Placement", "SignScale", 1f,
            new ConfigDescription("Size of the sign in the hammer preview and when placed. Existing signs are unchanged.",
                new AcceptableValueRange<float>(.25f, 4f)));
        _larger = config.Bind("Placement", "IncreaseSize", new KeyboardShortcut(KeyCode.RightBracket),
            "Enlarge the sign hammer preview by 0.25. Only active while placing a sign.");
        _smaller = config.Bind("Placement", "DecreaseSize", new KeyboardShortcut(KeyCode.LeftBracket),
            "Shrink the sign hammer preview by 0.25. Only active while placing a sign.");
    }

    internal static float CurrentScale => SignSettings.InRange(_scale?.Value ?? 1f, .25f, 4f) ? _scale?.Value ?? 1f : 1f;

    internal static bool IsLocalPlacement(Sign sign) => Player.m_localPlayer &&
        Player.m_localPlayer.IsOwner() && sign.GetComponent<Piece>() &&
        sign.GetComponent<Piece>().GetCreator() == Player.m_localPlayer.GetPlayerID();

    internal static void Preview(Player player, GameObject ghost, bool readInput)
    {
        if (!player || player != Player.m_localPlayer || !ghost || !ghost.GetComponent<Sign>() ||
            Utils.GetPrefabName(ghost) != "sign") return;
        // Never change a live world object if another mod supplies an unexpected ghost.
        var view = ghost.GetComponent<ZNetView>();
        if (view && view.IsValid()) return;
        var preview = ghost.GetComponent<SignPlacementPreview>() ?? ghost.AddComponent<SignPlacementPreview>();
        if (readInput && _inputFrame != Time.frameCount && !SignEditor.BlockGameplay && TakeInput(player))
        {
            _inputFrame = Time.frameCount;
            bool larger = _larger.Value.IsDown(), smaller = _smaller.Value.IsDown();
            if (larger != smaller) _scale.Value = Mathf.Clamp(CurrentScale + (larger ? .25f : -.25f), .25f, 4f);
        }
        preview.Apply(CurrentScale, player);
    }
}

internal sealed class SignPlacementPreview : MonoBehaviour
{
    private Vector3 _baseScale;
    private float _shownScale = -1;
    private void Awake() => _baseScale = transform.localScale;
    internal void Apply(float scale, Player player)
    {
        transform.localScale = _baseScale * scale;
        if (_shownScale == scale) return;
        _shownScale = scale;
        player.Message(MessageHud.MessageType.TopLeft, $"Sign size: {scale:0.##}x — [ smaller / ] larger (configurable)");
    }
    private void OnDestroy() => transform.localScale = _baseScale;
}

[HarmonyPatch(typeof(Player), "SetupPlacementGhost")]
internal static class SignPlacementSetupPatch
{
    private static void Postfix(Player __instance, GameObject ___m_placementGhost) =>
        SignPlacement.Preview(__instance, ___m_placementGhost, false);
}

[HarmonyPatch(typeof(Player), "UpdatePlacementGhost", typeof(bool))]
internal static class SignPlacementUpdatePatch
{
    // Set geometry before vanilla evaluates snapping, contact offsets and placement validity.
    private static void Prefix(Player __instance, GameObject ___m_placementGhost) =>
        SignPlacement.Preview(__instance, ___m_placementGhost, true);
}
