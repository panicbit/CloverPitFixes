using HarmonyLib;
using Panik;
using UnityEngine;

namespace CloverPitFixes.Fixes;

// Fixes camera moving out of bounds when game not focused
class FixCameraMovingOutOfBounds
{
    [HarmonyPatch(typeof(Master), "Update")]
    [HarmonyPrefix]
    static bool Patch()
    {
        if (!Application.isFocused)
        {
            return false;
        }

        return true;
    }
}
