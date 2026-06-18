// =====================================================================================
// COMPONENT: ExecuteMachineRepairAction.cs
// DESCRIPTION: Unity Behavior Graph Action node that handles the physical repair 
//              interaction between the robot and damaged plant machinery.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;
using Action = Unity.Behavior.Action;

using VestigiumSim.Core;
using VestigiumSim.Priority;
using VestigiumSim.Issues;
using VestigiumSim.Interface;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "ExecuteMachineRepair", story: "Conserta a maquina danificada", category: "Action", id: "d0950dcd84efdfb40ac12ebb72d6852d")]
public partial class ExecuteMachineRepairAction : Action
{
    [SerializeField] private float _interactionRange = 2.5f;

    private VestigiumRobot _robot;
    private TaskManager _taskManager;

    // This method runs one time when the action node starts playing in the behavior tree
    protected override Status OnStart()
    {
        // Get the central robot and task manager instances if they are not defined yet
        _robot ??= CoreHub.Instance.RoboCentral;
        _taskManager ??= CoreHub.Instance.taskManager;

        // Update the visual interface to show the robot is repairing
        TelemetryManager.Instance.actionText.text = "REPARANDO";

        // Fail the action immediately if the robot does not have a valid location to go
        if (_robot.GetCurrentTargetPosition() == Vector3.zero) return Status.Failure;

        return Status.Running;
    }

    // This method runs every frame while the action node is in the Running state
    protected override Status OnUpdate()
    {
        // Calculate the distance space between the robot's current position and its target
        float distance = Vector3.Distance(_robot.transform.position, _robot.GetCurrentTargetPosition());

        if (distance > _interactionRange) 
        {
            return Status.Failure;
        }

        // Get the active task from the manager and check if the task or its target are empty
        ISensorTrace currentTask = _taskManager.GetCurrentTask();
        if (currentTask == null || currentTask.RepairTarget == null) return Status.Failure;

        // Try to get the Issue component from the target object, or look in its parent object if not found
        Issue targetMachine = currentTask.RepairTarget.GetComponentInParent<Issue>() ?? currentTask.RepairTarget.GetComponent<Issue>();

        // Check if we found the machine script and if the machine is actually broken
        if (targetMachine != null && targetMachine.hasIssue)
        {
            // Repair the machine and remove energy from the robot battery
            targetMachine.Fix();
            _robot.ApplyRepairEnergyLoss();

            // Check if there are other broken machines waiting in the task manager line
            if (_taskManager != null && _taskManager.HasPendingIssues())
            {
                // Find the next most important task to do
                _taskManager.EvaluateBestTask();
                // Update the behavior tree memory to tell the robot to keep working
                _robot.behaviorAgent.SetVariableValue("IssueDetected?", true);
            }
            else 
            {
                // If there is no other problem, clear the robot target
                _robot.ClearTarget();
            }

            // Finish the node with success because the repair is done
            return Status.Success;
        }

        // Return failure if the machine was not found or was not broken
        return Status.Failure;
    }
}