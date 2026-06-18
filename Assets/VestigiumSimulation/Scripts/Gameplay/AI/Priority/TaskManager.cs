// =====================================================================================
// COMPONENT: TaskManager.cs
// DESCRIPTION: Task management controller handling runtime prioritization and intent stability.
//              Strictly relies on gravity-severity priority algorithms without distance bias.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System.Collections.Generic;
using UnityEngine;

using VestigiumSim.Core;
using VestigiumSim.Interface;
using VestigiumSim.Issues;

namespace VestigiumSim.Priority
{
    // Controller responsible for tracking plant issues and assigning them to the robot based on severity.
    public class TaskManager : MonoBehaviour
    {
        private readonly List<ISensorTrace> _detectedIssues = new List<ISensorTrace>();
        private VestigiumRobot _robot;
        private ISensorTrace _currentPriorityTask;

        private void Start()
        {
            _robot ??= CoreHub.Instance.RoboCentral;
        }

        // Registers a newly detected issue from the sensors and triggers a target re-evaluation.
        public void RegisterIssue(ISensorTrace newIssue)
        {
            if (newIssue == null || _detectedIssues.Contains(newIssue)) return;

            _detectedIssues.Add(newIssue);
            EvaluateBestTask();
        }

        // Processes the active issues list, handles cleanup, and updates the robot navigation target if priority shifts.
        public void EvaluateBestTask()
        {
            CleanupResolvedIssues();

            if (_detectedIssues.Count == 0)
            {
                if (_currentPriorityTask != null)
                {
                    _currentPriorityTask = null;
                    _robot.ClearTarget();
                }
                return;
            }

            ISensorTrace bestCandidate = GetHighestPriorityTask();

            if (bestCandidate != null && bestCandidate != _currentPriorityTask)
            {
                _currentPriorityTask = bestCandidate;
                _robot.SetTargetPosition(_currentPriorityTask.RepairTarget.transform.position);

                #if UNITY_EDITOR
                Debug.Log($"<color=cyan>[TaskManager]</color> Focus changed: {_currentPriorityTask.RepairTarget.name} (Highest Priority)");
                #endif
            }
        }

        // Iterates through all active anomalies to find the one with the highest severity score.
        private ISensorTrace GetHighestPriorityTask()
        {
            ISensorTrace best = null;
            float highestPriority = float.MinValue;
            float battery = _robot.GetBatteryLevel();

            foreach (var issue in _detectedIssues)
            {
                float priority = PriorityLogic.CalculatePriorityLevel(issue.Urgency, battery);

                if (priority > highestPriority)
                {
                    highestPriority = priority;
                    best = issue;
                }
            }
            return best;
        }

        // Removes all resolved tasks from the tracking list and resets the current task tracking pointer if needed.
        private void CleanupResolvedIssues()
        {
            _detectedIssues.RemoveAll(issue => 
            {
                bool resolved = IsIssueResolved(issue);
                
                if (resolved && issue == _currentPriorityTask) 
                    _currentPriorityTask = null;
                    
                return resolved;
            });
        }

        // Validates whether a specific machine has already been fixed or missing from the scene hierarchy.
        private bool IsIssueResolved(ISensorTrace trace)
        {
            if (trace == null || trace.RepairTarget == null) return true;
            
            var issueComponent = trace.RepairTarget.GetComponentInParent<Issue>();
            return issueComponent == null || !issueComponent.hasIssue;
        }

        // Checks if there are any active anomalies pending handling in the plant.
        public bool HasPendingIssues()
        {
            CleanupResolvedIssues();
            return _detectedIssues.Count > 0;
        }

        // Returns the total count of unresolved anomalies currently being tracked.
        public int GetPendingIssuesCount()
        {
            if (_detectedIssues != null) 
                return _detectedIssues.Count;            
            return 0;
        }
        public ISensorTrace GetCurrentTask()
        {
            return _currentPriorityTask;
        }
    }
}