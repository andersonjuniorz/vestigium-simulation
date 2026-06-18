// =====================================================================================
// COMPONENT: GeradorDeVapor.cs
// DESCRIPTION: Represents the Steam Generator machine. Simulates constant pressure 
//              accumulation and triggers a high-priority issue when safety limits are breached.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Issues;

namespace VestigiumSim.Machines
{
    // Steam Generator component that manages internal pressure tracking and relief valves.
    public class GeradorDeVapor : Issue
    {
        [Header("Pressure Settings")]
        public float currentPressure = 50f;
        public float safetyLimit = 120f;
        public float pressureIncreaseRate = 0.001f;

        private float _initialPressure;
        private float _initialRate;

        protected override void Awake()
        {
            base.Awake();
            
            // Cache inspector values during initialization
            _initialPressure = currentPressure;
            _initialRate = pressureIncreaseRate;
        }

        protected override void Update()
        {
            // Simulate continuous internal pressure accumulation
            currentPressure += pressureIncreaseRate * Time.deltaTime;

            // Determine issue state based on the pressure safety threshold
            hasIssue = currentPressure > safetyLimit;

            // Execute the sensor sphere expansion logic from the base class
            base.Update();
        }

        public override void ResetMachine()
        {
            // Clear the sensor radius and base issue state
            base.ResetMachine();
            
            // Restore physical pressure variables to their original cached parameters
            currentPressure = _initialPressure;
            pressureIncreaseRate = _initialRate;

            // Persistent task priority level for the robot AI system
            priority = 3;

            #if UNITY_EDITOR
            Debug.Log($"<color=white>[SYSTEM]</color> Relief valves on {gameObject.name} operated. Nominal pressure restored.");
            #endif
        }
    }
}