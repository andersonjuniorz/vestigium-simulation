// =====================================================================================
// COMPONENT: MoveToWaypointAction.cs
// DESCRIPTION: Unity Behavior Graph Action node that manages the robot agent's patrol
//              routine through a list of predefined structural waypoints.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Properties;
using Unity.Behavior;
using Action = Unity.Behavior.Action;

using VestigiumSim.Core;


[Serializable, GeneratePropertyBag]
[NodeDescription(name: "MoveToWaypointAction", story: "Patrol via Waypoints", category: "Action", id: "0a5e90376a8a7e25296f650c71a8e9bc")]

public partial class MoveToWaypointAction : Action
{
    private VestigiumRobot _robot;
    private List<GameObject> _waypoints;
    private int _currentWaypointIndex;
    private bool _isPatrolComplete;

    private const float ArrivalBuffer = 0.2f; 

    protected override Status OnStart()
    {
        // Initialize global reference to the central robot system
        if (_robot == null) _robot = CoreHub.Instance.RoboCentral;
        TelemetryManager.Instance.actionText.text = "PATRULHANDO";
        
        _isPatrolComplete = false;
        _currentWaypointIndex = 0;
        _waypoints = _robot.GetWaypoints();

        // Fail node execution immediately if no valid path data exists
        if (_waypoints == null || _waypoints.Count == 0) return Status.Failure;

        // Trigger the initial navigation command to the first node location
        _robot.MoveTo(_waypoints[_currentWaypointIndex].transform.position);
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (_isPatrolComplete) return Status.Success;

        // Check physical arrival state based on the distance threshold buffer
        if (_robot.HasReachedDestination(ArrivalBuffer))
        {
            _currentWaypointIndex++;

            // Verify if the agent completed all nodes in the path configuration
            if (_currentWaypointIndex >= _waypoints.Count)
            {
                _isPatrolComplete = true;
                
                // Apply centralized metrics update and energy deductions
                _robot.ApplyPatrolEnergyLoss();
                _robot.IncrementPatrolCycle();
                
                return Status.Success;
            }
            
            // Advance agent position target coordinates to the next node link
            _robot.MoveTo(_waypoints[_currentWaypointIndex].transform.position);
        }

        return Status.Running;
    }

    // Stop agent navigation movement loop safely when the state sequence ends
    protected override void OnEnd() => _robot.StopMoving();
}