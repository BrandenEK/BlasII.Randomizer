using BlasII.ModdingAPI;
using BlasII.ModdingAPI.Assets;
using Il2CppTGK.Game;
using Il2CppTGK.Game.Components.Abilities;
using System.Linq;

namespace BlasII.Randomizer.Features.StartingEquipment;

internal class StartingEquipmentHandler
{
    private bool _isNewGame = false;

    /// <summary>
    /// Sets associated variables that a new game has begun
    /// </summary>
    public void OnNewGame()
    {
        Main.Randomizer.SetQuestValue("ST00", "WEAPON_EVENT", true);
        Main.Randomizer.SetQuestValue("ST00", "INTRO", true);
        _isNewGame = true;
    }

    /// <summary>
    /// Gives the starting equipment if this is a new game
    /// </summary>
    public void GiveStartingEquipment()
    {
        if (!_isNewGame)
            return;

        ModLog.Info("Giving starting equipment");

        var settings = Main.Randomizer.CurrentSettings;
        _isNewGame = false;

        // Unlock starting weapon
        var weapon = AssetStorage.Weapons[(WEAPON_IDS)settings.RealStartingWeapon];
        CoreCache.EquipmentManager.Unlock(weapon);
        CoreCache.PlayerSpawn.PlayerControllerRef.GetAbility<ChangeWeaponAbility>().ChangeWeapon(weapon);

        // Give lance
        AssetStorage.PlayerInventory.AddItemAsync(AssetStorage.QuestItems["QI70"]);

        // Fill orb xp
        if (settings.MartyrdomExperience == 2 || settings.MartyrdomExperience == 3)
        {
            AssetStorage.PlayerStats.SetCurrentUpgrades(AssetStorage.RangeStats["OrbExperience"], 40);
        }

        // TEMPORARY: lock certain abilities because I have no idea how they persist
        var abilities = new ABILITY_IDS[] { ABILITY_IDS.AirDash, ABILITY_IDS.AirJump, ABILITY_IDS.GlassWalk, ABILITY_IDS.GoldFlask, ABILITY_IDS.MagicRingClimb, ABILITY_IDS.WallClimb };
        foreach (var ability in abilities.Select(x => AssetStorage.Abilities[x]))
            CoreCache.AbilitiesUnlockManager.SetAbility(ability, false);
    }
}
