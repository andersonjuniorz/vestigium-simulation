// =====================================================================================
// COMPONENT: PriorityLogic.cs
// DESCRIPTION: Static library for calculating agent task execution ranking.
//              Focuses purely on anomaly severity and battery constraints.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;

namespace VestigiumSim.Priority
{
    // Mathematical processor used by the TaskManager to rank facility repair objectives.
    public static class PriorityLogic
    {
        public static float CalculatePriorityLevel(int urgency, float battery)
        {
            // Square the base urgency weight to heavily prioritize higher critical plant states
            float urgencyWeight = Mathf.Pow(urgency, 2); 

            // Clamp battery normalization to prevent low battery states from zeroes or negatives
            float batteryFactor = Mathf.Clamp(battery / 100f, 0.5f, 1f);

            // Combine weight factors to resolve final hierarchy calculation output
            return urgencyWeight * batteryFactor;
        }
    }
}