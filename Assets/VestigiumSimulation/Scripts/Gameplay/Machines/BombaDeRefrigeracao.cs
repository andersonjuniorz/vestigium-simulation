// =====================================================================================
// COMPONENT: BombaDeRefrigeracao.cs
// DESCRIPTION: Represents the Cooling Pump machine. Simulates fluid leakage and 
//              triggers a critical issue when coolant levels drop below a safe threshold.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Issues;

namespace VestigiumSim.Machines
{
    // Cooling Pump component that manages fluid levels, leakage, and robot alerts.
    public class BombaDeRefrigeracao : Issue
    {
        [Header("Pump Settings")]
        public float coolantLevel = 100f;
        public float criticalLevel = 20f;
        public float leakSpeed = 0.001f;

        private float _initialLevel;
        private float _initialLeakSpeed;

        protected override void Awake()
        {
            base.Awake();
            
            // Cache inspector values during initialization
            _initialLevel = coolantLevel;
            _initialLeakSpeed = leakSpeed;
        }

        protected override void Update()
        {
            // Simulate continuous fluid drainage
            if (coolantLevel > 0)
            {
                coolantLevel -= leakSpeed * Time.deltaTime;
            }

            // Define issue state based on the critical fluid threshold
            hasIssue = coolantLevel <= criticalLevel;

            // Execute the sensor sphere expansion logic from the base class
            base.Update();
        }

        public override void ResetMachine()
        {
            // Clear the sensor radius and base issue state
            base.ResetMachine();
            
            // Restore physical pump variables to their original cached parameters
            coolantLevel = _initialLevel;
            leakSpeed = _initialLeakSpeed;

            // Persistent task priority level for the robot AI system
            priority = 3;

            #if UNITY_EDITOR
            Debug.Log($"<color=green>[MAINTENANCE]</color> Pump {gameObject.name} refilled and leaks sealed successfully.");
            #endif
        }
    }
}