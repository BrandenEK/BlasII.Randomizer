using HarmonyLib;
using Il2CppTGK.Game.Managers;

namespace BlasII.Randomizer.Features.StartingEquipment;

/// <summary>
/// Give starting equipment if player just spawned in a new game
/// </summary>
[HarmonyPatch(typeof(AbilityLockManager), nameof(AbilityLockManager.OnPlayerSpawned))]
class AbilityLockManager_OnPlayerSpawned_Patch
{
    public static void Postfix()
    {
        Main.Randomizer.StartingEquipmentHandler.GiveStartingEquipment();
    }
}
