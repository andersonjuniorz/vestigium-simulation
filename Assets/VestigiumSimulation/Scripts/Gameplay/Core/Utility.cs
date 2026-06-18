// =====================================================================================
// COMPONENT: Utility.cs
// DESCRIPTION: Static helper library containing global project extension methods and
//              utility scoring math formulas to keep AI decision components clean.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;

namespace VestigiumSim.Core
{
    // General purpose static utility library processing bitwise operations and scoring math
    public static class Utility
    {
        // Checks if a specific physics layer index is enabled inside a LayerMask structure
        public static bool Contains(this LayerMask mask, int layer)
        {
            // Executes a bitwise shift and mask evaluation to abstract binary arithmetic
            return mask == (mask | (1 << layer));
        }

        // Calculates a unified utility score using urgency, range, and operational constraints
        public static float CalculateUtilityScore(int urgency, float battery)
        {
            float normalizedBattery = Mathf.Clamp(battery / 100f, 0.1f, 1f);
            
            return urgency / normalizedBattery;
        }
    }
}