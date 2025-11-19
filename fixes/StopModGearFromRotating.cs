using HarmonyLib;
using Panik;
using UnityEngine;

namespace CloverPitFixes.Fixes;

// Stops the modded indicator gear from rotating
class StopModGearFromRotating
{
    [HarmonyPatch(typeof(IsModdedScreenScript), "Update")]
    [HarmonyPostfix]
    static void Patch(IsModdedScreenScript __instance)
    {
        __instance.gearImage.transform.SetLocalZAngle(0.0f);
    }
}
