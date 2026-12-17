using BlasII.ModdingAPI;
using HarmonyLib;
using Il2CppPlaymaker.UI;
using System.Linq;

namespace BlasII.Randomizer.Features.PopupMessages;

/// <summary>
/// Skip displaying a message when interacting with certain objects
/// </summary>
[HarmonyPatch(typeof(ShowPopupMessage), nameof(ShowPopupMessage.OnEnter))]
class ShowPopupMessage_OnEnter_Patch
{
    public static bool Prefix(ShowPopupMessage __instance)
    {
        string message = __instance.messageId?.name ?? "INVALID_id";
        Main.Randomizer.PopupMessageHandler.CacheNextPopup(__instance.messageId);

        if (!SKIPPED_MESSAGES.Contains(message))
            return true;

        ModLog.Info($"Skipping popup: {message}");
        __instance.Finish();
        return false;
    }

    private static readonly string[] SKIPPED_MESSAGES =
    [
        "MSG_10101_id", // Mud key breaking
        "MSG_10102_id", // Mea Culpa Hilt loss
        "MSG_10103_id", // Mea Culpa Hilt retrieval
    ];
}
