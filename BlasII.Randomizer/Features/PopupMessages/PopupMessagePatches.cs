using BlasII.ModdingAPI;
using BlasII.Randomizer.Settings;
using HarmonyLib;
using Il2CppPlaymaker.UI;
using Il2CppTGK.Game.Components.UI;
using Il2CppTGK.Game.Managers;
using System.Linq;

namespace BlasII.Randomizer.Features.PopupMessages;

/// <summary>
/// Change display message when interacting with certain objects
/// </summary>

// When this method is patched, even without anything, and a popup is shown, it crashes the game...

//[HarmonyPatch(typeof(PopupMessageLogic), nameof(PopupMessageLogic.ShowMessageAndWaitAsync))]
//class PopupMessageLogic_ShowMessageAndWaitAsync_Patch
//{
//    public static void Prefix(PopupMessageLogic __instance, PopupMessage message)
//    {
//        ModLog.Info("Showing popup: " + message?.name);

//        // When reading the CR door, show how many keys you must find
//        if (message?.name == "MSG_0003")
//        {
//            string text = Main.Randomizer.LocalizationHandler.Localize("popup/keys").Replace("*", Main.Randomizer.CurrentSettings.RealRequiredKeys.ToString());
//            __instance.textCtrl.SetText(text);
//            return;
//        }

//        // When pressing the display button, show the current settings
//        if (message?.name == "TESTPOPUP")
//        {
//            string text = Main.Randomizer.CurrentSettings.FormatInfo();
//            __instance.textCtrl.SetText(text);
//            return;
//        }
//    }
//}

[HarmonyPatch(typeof(UIManager), nameof(UIManager.OnUpdate))]
class UIManager_OnUpdate_Patch
{
    public static void Postfix(UIManager __instance)
    {
        var window = __instance.ObtainForemostWindow();

        if (window == null || window.GetIl2CppType().Name != "PopupMessageLogic" || NextPopupToShow == null)
            return;

        var popupWindow = window.Cast<PopupMessageLogic>();

        // When reading the CR door, show how many keys you must find
        if (NextPopupToShow == "MSG_0003_id")
        {
            string text = Main.Randomizer.LocalizationHandler.Localize("popup/keys").Replace("*", Main.Randomizer.CurrentSettings.RealRequiredKeys.ToString());
            popupWindow.textCtrl.SetText(text);
            return;
        }

        // When pressing the display button, show the current settings
        if (NextPopupToShow == "TESTPOPUP_id")
        {
            string text = Main.Randomizer.CurrentSettings.FormatInfo();
            popupWindow.textCtrl.SetText(text);
            return;
        }
    }

    public static string NextPopupToShow { get; set; } = null;
}

/// <summary>
/// Skip display message when interacting with certain objects
/// </summary>
[HarmonyPatch(typeof(ShowPopupMessage), nameof(ShowPopupMessage.OnEnter))]
class ShowPopupMessage_OnEnter_Patch
{
    public static bool Prefix(ShowPopupMessage __instance)
    {
        string message = __instance.messageId?.name ?? "INVALID_id";
        UIManager_OnUpdate_Patch.NextPopupToShow = message;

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
