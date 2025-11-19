using HarmonyLib;
using Panik;
using UnityEngine;

namespace CloverPitFixes.Fixes;

// Disables the warning at the start of the game that
// warns about unsupported controllers.
class DisableUnsupportedGamepadWarning
{
    [HarmonyPatch(typeof(Controls), "PlayersUpdate")]
    [HarmonyPrefix]
    static void Patch(ref bool ___controllerNotSupported_Showed)
    {
        ___controllerNotSupported_Showed = true;
    }
}
