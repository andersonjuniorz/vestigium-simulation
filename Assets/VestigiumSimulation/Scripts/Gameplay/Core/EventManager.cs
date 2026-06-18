// =====================================================================================
// COMPONENT: EventManager.cs
// DESCRIPTION: Global event broker system. Centralizes decouple communication between 
//              UI, Input, and Simulation core states using multicast delegates.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System;

namespace VestigiumSim.Core
{
    // Static event hub handling decoupled publisher-subscriber patterns across subsystems
    public static class EventManager
    {
        // --------------------------------------------------------
        // UI FLOW EVENTS
        // --------------------------------------------------------
        
        // Triggered when the simulation lifecycle halts to await a terminal user confirmation
        public static event Action AoAguardarConfirmacao;
        public static void DispararAguardarConfirmacao() => AoAguardarConfirmacao?.Invoke();

        // --------------------------------------------------------
        // INPUT EVENTS (Player Triggers)
        // --------------------------------------------------------
        
        // Dispatched when the pause hardware command modifier is registered by the player
        public static event Action AoPausar;
        public static void DispararPause() => AoPausar?.Invoke();

        // Broadcasted to toggle runtime visibility of diagnostic telemetry data streams
        public static event Action AoAlternarTelemetria;
        public static void DispararAlternarTelemetria() => AoAlternarTelemetria?.Invoke();

        // --------------------------------------------------------
        // STATE EVENTS (Simulation Milestones)
        // --------------------------------------------------------
        
        // Dispatched once the factory setup finishes loading and physical execution starts
        public static event Action AoIniciarSimulacao;
        public static void DispararInicioSimulacao() => AoIniciarSimulacao?.Invoke();
    }
}