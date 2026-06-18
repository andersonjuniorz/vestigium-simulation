// =====================================================================================
// COMPONENT: AIIssuePerception.cs
// DESCRIPTION: Robot perception component. Responsible for detecting sensory traces 
//              and identifying environmental issues using trigger collisions.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;

using VestigiumSim.Core;
using VestigiumSim.Interface;
using VestigiumSim.Priority;

namespace VestigiumSim.Issues
{
    // This script handles the robot's sensor field to find problems in the environment
    public class AIIssuePerception : MonoBehaviour
    {
        [Header("Configurações de Detecção")]
        public LayerMask issueLayer;
        private TaskManager _taskManager;

        // This method runs one time when the script is loaded in the game
        void Start()
        {
            // Get the task manager from the central hub if it is not set yet
            _taskManager ??= CoreHub.Instance.taskManager;
        }

        // This physics method runs every time an object enters the robot's trigger collider
        private void OnTriggerEnter(Collider other)
        {
            // Check if the object that entered the trigger has a layer that we want to detect
            if (issueLayer.Contains(other.gameObject.layer))
            {
                // Try to find the sensor trace interface in the object or its parent objects
                var detectedIssue = other.GetComponentInParent<ISensorTrace>();
                
                // If we successfully found the interface, proceed to register the problem
                if (detectedIssue != null) RegisterIssueOnBlackboard(detectedIssue);
            }
        }

        // This method sends the detected problem to the central task list to be processed
        private void RegisterIssueOnBlackboard(ISensorTrace issue)
        {
            // Only print this log message when we are testing inside the Unity Editor
            #if UNITY_EDITOR
            Debug.Log($"[Perception] Trace detected: {issue.Type} | Urgency: {issue.Urgency}");
            #endif

            // Check if the task manager exists to avoid breaking the code with null errors
            if (_taskManager != null)
            {
                // Send the issue information to the task manager list
                _taskManager.RegisterIssue(issue);
            }
            else
            {
                // Print a red error in the console to warn the developer that the manager is missing
                Debug.LogError("[Perception] TaskManager missing! Check components on the root object.");
            }
        }
    }
}