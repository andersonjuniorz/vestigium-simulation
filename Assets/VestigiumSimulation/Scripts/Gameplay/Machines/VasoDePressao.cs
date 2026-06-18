// =====================================================================================
// COMPONENT: VasoDePressao.cs
// DESCRIPTION: Represents a Pressure Vessel machine. Manages safety valve states,
//              internal temperature tracking, and coordinates with the base issue system.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Issues;

namespace VestigiumSim.Machines
{
    // Pressure Vessel component that handles thermodynamic alerts and valve safety.
    public class VasoDePressao : Issue
    {
        [Header("Mechanical Settings")]
        public float internalTemperature = 300f; 
        public bool isValveOpen = false;

        protected override void Update()
        {
            // The issue status is driven directly by the safety valve state
            hasIssue = isValveOpen;

            // Execute the sensor sphere expansion logic from the base class
            base.Update();
        }

        // Opens the valve and activates the issue state
        public override void TriggerIssue()
        {
            base.TriggerIssue(); 
            isValveOpen = true; 
        }

        public override void ResetMachine()
        {
            // Clear the sensor radius and base issue state
            base.ResetMachine();
            
            // Specific vessel logic: Close the valve and stabilize internal temperature
            isValveOpen = false;
            internalTemperature = 300f; 
            
            // Persistent task priority level for the robot AI system
            priority = 5;

            #if UNITY_EDITOR
            Debug.Log($"<color=blue>[REPAIR]</color> Safety valve on {gameObject.name} closed and pressure stabilized.");
            #endif
        }
    }
}