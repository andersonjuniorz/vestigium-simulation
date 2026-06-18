// =====================================================================================
// COMPONENT: ReatorNuclear.cs
// DESCRIPTION: Represents the Nuclear Reactor machine. Simulates radiation leakage 
//              and triggers critical issues when safety thresholds are breached.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Issues;

namespace VestigiumSim.Machines
{
    // Nuclear Reactor component that manages radiation levels and alerts.
    public class ReatorNuclear : Issue
    {
        [Header("Radiation Monitoring")]
        public float nivelRadiacao = 0.1f;
        public float limiteSeguranca = 5.0f;
        public float taxaVazamento = 0.001f;

        private float _initialRadiacao;
        private float _initialTaxaVazamento;

        protected override void Awake()
        {
            base.Awake();
            
            // Cache inspector values during initialization
            _initialRadiacao = nivelRadiacao;
            _initialTaxaVazamento = taxaVazamento;
        }

        protected override void Update()
        {
            // Simulate containment failure and radiation increase
            nivelRadiacao += taxaVazamento * Time.deltaTime;

            // Determine issue state based on the radiation safety threshold
            hasIssue = nivelRadiacao > limiteSeguranca;

            // Execute the sensor sphere expansion logic from the base class
            base.Update();
        }

        public override void ResetMachine()
        {
            // Clear the sensor radius and base issue state
            base.ResetMachine();
            
            // Restore physical core variables to their original cached parameters
            nivelRadiacao = _initialRadiacao;
            taxaVazamento = _initialTaxaVazamento;
            
            // Persistent task priority level for the robot AI system
            priority = 5;

            #if UNITY_EDITOR
            Debug.Log($"<color=cyan>[SYSTEM]</color> {gameObject.name}: Decontamination protocol complete. Parameters restored.");
            #endif
        }
    }
}