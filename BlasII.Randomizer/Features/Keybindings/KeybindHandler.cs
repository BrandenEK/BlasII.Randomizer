using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Input;
using Il2CppTGK.Game;
using Il2CppTGK.Game.PopupMessages;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BlasII.Randomizer.Features.Keybindings;

/// <summary>
/// Handles keybindings and processing input
/// </summary>
internal class KeybindHandler
{
    private readonly InputHandler _input;

    public KeybindHandler(InputHandler input)
    {
        _input = input;

        input.RegisterDefaultKeybindings(new Dictionary<string, KeyCode>()
        {
            { "DisplaySettings", KeyCode.F8 },
            { "RespawnPlayer", KeyCode.F9 },
        });
    }

    public void OnUpdate()
    {
        if (_input.InputBlocked)
            return;

        if (_input.GetKeyDown("DisplaySettings"))
            Keybind_Settings();

        //if (_input.GetKeyDown("RespawnPlayer"))
        //    Keybind_Respawn();

#if DEBUG
        if (Input.GetKeyDown(KeyCode.KeypadMinus))
            Keybind_Debug();
#endif

    }

    private void Keybind_Settings()
    {
        ModLog.Info("Displaying settings");
        var message = Resources.FindObjectsOfTypeAll<PopupMessageID>().First(x => x.name == "TESTPOPUP_id");

        Main.Randomizer.PopupMessageHandler.CacheNextPopup(message);
        CoreCache.UINavigationHelper.ShowPopupMessageAsync(message, false, new Il2CppSystem.Threading.CancellationToken());
    }

    // Not sure if this works so I am temporarily disabling it
    private void Keybind_Respawn()
    {
        ModLog.Info("Respawning player");

        CoreCache.UINavigationHelper.ShowLoadingWindow();
        CoreCache.PlayerSpawn.SpawnFromPrieDieu();
    }

    private void Keybind_Debug()
    {
        ModLog.Error("DEBUG INPUT");
    }
}
