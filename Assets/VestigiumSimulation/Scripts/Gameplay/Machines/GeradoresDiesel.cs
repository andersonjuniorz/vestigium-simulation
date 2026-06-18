// =====================================================================================
// COMPONENT: GeradoresDiesel.cs
// DESCRIPTION: Represents the Diesel Generator machine. Simulates engine temperature 
//              increase and triggers a medium-priority issue when overheating occurs.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Issues;

namespace VestigiumSim.Machines
{
    // Diesel Generator component that handles engine temperature tracking and overheating.
    public class GeradoresDiesel : Issue
    {
        [Header("Engine Settings")]
        public float engineTemperature = 40f;
        public float overheatThreshold = 95f;
        public float heatRate = 0.5f;

        private float _initialTemp;
        private float _initialHeatRate;

        protected override void Awake()
        {
            base.Awake();
            
            // Cache inspector values during initialization
            _initialTemp = engineTemperature;
            _initialHeatRate = heatRate;
        }

        protected override void Update()
        {
            // Simulate natural engine heating process over time
            engineTemperature += heatRate * Time.deltaTime;
            
            // Define issue state based on the overheating safety threshold
            hasIssue = engineTemperature > overheatThreshold;
            
            // Execute the sensor sphere expansion logic from the base class
            base.Update();
        }

        public override void ResetMachine()
        {
            // Clear the sensor radius and base issue state
            base.ResetMachine();
            
            // Restore physical engine variables to their original cached parameters
            engineTemperature = _initialTemp;
            heatRate = _initialHeatRate;

            // Persistent task priority level for the robot AI system
            priority = 1;

            #if UNITY_EDITOR
            Debug.Log($"<color=orange>[MAINTENANCE]</color> Cooling system for {gameObject.name} restored and engine cooled down.");
            #endif
        }
    }
}