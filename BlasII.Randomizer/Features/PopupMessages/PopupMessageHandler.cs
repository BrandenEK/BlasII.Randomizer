using BlasII.ModdingAPI;
using BlasII.Randomizer.Settings;
using Il2CppTGK.Game;
using Il2CppTGK.Game.Components.UI;
using Il2CppTGK.Game.PopupMessages;

namespace BlasII.Randomizer.Features.PopupMessages;

/// <summary>
/// Handles modifying the PopupMessageLogic whenever a special one should be displayed
/// </summary>
internal class PopupMessageHandler
{
    private string _nextPopupToShow = null;

    public void OnUpdate()
    {
        var window = CoreCache.UIManager.ObtainForemostWindow();

        if (window == null || window.GetIl2CppType().Name != "PopupMessageLogic" || _nextPopupToShow == null)
            return;

        var popupWindow = window.Cast<PopupMessageLogic>();

        // When reading the CR door, show how many keys you must find
        if (_nextPopupToShow == "MSG_0003_id")
        {
            string text = Main.Randomizer.LocalizationHandler.Localize("popup/keys").Replace("*", Main.Randomizer.CurrentSettings.RealRequiredKeys.ToString());
            popupWindow.textCtrl.SetText(text);
            return;
        }

        // When pressing the display button, show the current settings
        if (_nextPopupToShow == "TESTPOPUP_id")
        {
            string text = Main.Randomizer.CurrentSettings.FormatInfo();
            popupWindow.textCtrl.SetText(text);
            return;
        }
    }

    public void CacheNextPopup(PopupMessageID message)
    {
        ModLog.Info($"Caching next popup message: {message?.name}");
        _nextPopupToShow = message?.name;
    }
}
