// =====================================================================================
// COMPONENT: ISensorTrace.cs (and IssueType)
// DESCRIPTION: Defines the core types and interfaces for the telemetry and robot AI 
//              detection systems to identify and resolve machine failures.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;

namespace VestigiumSim.Interface
{
    // List of all types of environmental anomalies that can occur in the plant
    public enum IssueType
    {
        Nenhum = 0,
        VazamentoDeGas,       // Pressure Vessel and Steam Generator
        VazamentoDeLiquido,   // Cooling Pump
        Superaquecimento,     // Diesel Generators
        Radiacao              // Nuclear Reactor core
    }

    // Core contract for any target or machine that can be detected by the robot sensors
    public interface ISensorTrace
    {
        // The specific type of anomaly for telemetry analysis and AI logic
        IssueType Type { get; } 

        // The specific GameObject location where the robot must navigate to execute repairs
        GameObject RepairTarget { get; } 

        // Weight value used by the task manager to calculate execution priority
        int Urgency { get; } 

        // Trigger action executed by the Behavior Graph 'FixIssueAction' node
        void Fix(); 

        // Complete system restoration and physical parameter reset
        void ResetMachine();
    }
}