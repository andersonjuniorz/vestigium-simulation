// =====================================================================================
// COMPONENT: ReturnToChargerAction.cs
// DESCRIPTION: Unity Behavior Graph Action node that commands the robot agent to
//              return to its charging station when battery is low or patrol is complete.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;
using Action = Unity.Behavior.Action;

using VestigiumSim.Core;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ReturnToChargerAction", story: "Battery empty or patrol done? Return to charger", category: "Action", id: "49437906d9d8cc3bd8e31ee6d1a07057")]
public partial class ReturnToChargerAction : Action
{
    private VestigiumRobot _robot;
    private GameObject _charger;
    private const float ArrivalBuffer = 0.2f; // Distance threshold to consider arrived

    protected override Status OnStart()
    {
        // Initialize global references if they are empty
        if (_robot == null) _robot = CoreHub.Instance.RoboCentral;
        if (_charger == null) _charger = _robot.GetWaypointCharger();
        TelemetryManager.Instance.actionText.text = "CARREGANDO";
        
        // Command the robot pathfinder to move towards the charging station position
        _robot.MoveTo(_charger.transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        // The Action now only monitors physical arrival.
        if (_robot.HasReachedDestination(ArrivalBuffer))
        {
            // Stop navigation movement and trigger full battery restoration sequence
            _robot.StopMoving();
            _robot.RechargeFull(); 
            
            return Status.Success;
        }

        return Status.Running;
    }

    // Safety fallback execution path called when the behavior tree node ends execution
    protected override void OnEnd() => _robot.StopMoving();
}