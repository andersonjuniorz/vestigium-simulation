// =====================================================================================
// COMPONENT: VestigiumRobot.cs
// DESCRIPTION: Central controller actor for the autonomous robot entity.
//              Manages pathfinding, power consumption, and Blackboard state binding.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.AI;
using Unity.Behavior;

namespace VestigiumSim.Core
{    
    // Core hardware API interface layer executing locomotion mechanics and stamina cycles
    public class VestigiumRobot : MonoBehaviour
    { 
        [Header("Components")]
        public BehaviorGraphAgent behaviorAgent;
        private NavMeshAgent _navMesh;

        [Header("Energy Performance Parameters")]
        [SerializeField] private float _patrolEnergyCost = 5f; 
        [SerializeField] private float _repairEnergyCost = 2f;
        [SerializeField] private float _energyConsumptionRate = 0.05f; 


        #region Initialization

        private void Awake()
        {
            // Gather structural hardware components attached to this entity instance GameObject
            behaviorAgent = GetComponent<BehaviorGraphAgent>();
            _navMesh = GetComponent<NavMeshAgent>();
        }

        void Start()
        {
            GetWaypoints();
        }
            
        #endregion


        #region Battery and Cycle Loops

        public float GetBatteryLevel()
        {
            // Extract the current remaining storage value tracked within the graph properties
            if (behaviorAgent.GetVariable("Battery", out var batteryVar))
            {
                return (float)batteryVar.ObjectValue;
            }

            return 0f;
        }

        public void ConsumeBattery(float amount)
        {
            // Decrement structural power cell arrays while clamping runtime boundaries safely to absolute zero
            float current = GetBatteryLevel();
            behaviorAgent.SetVariableValue("Battery", Mathf.Max(current - amount, 0));
        }

        public void RechargeFull()
        {
            // Restore entire battery storage capacitor parameters and clear circuit loop counters
            behaviorAgent.SetVariableValue("Battery", 100f);
            behaviorAgent.SetVariableValue("CurrentlyPatrolCycles", 0);
        }

        public void IncrementPatrolCycle()
        {
            // Add a completed node execution traversal step onto the behavior property data context
            if (behaviorAgent.GetVariable<int>("CurrentlyPatrolCycles", out var cycleVar))
                behaviorAgent.SetVariableValue("CurrentlyPatrolCycles", cycleVar.Value + 1);
        }

        // Subsystem interfaces to trigger discharge states based on agent action execution steps
        public void ApplyPatrolEnergyLoss() => ConsumeBattery(_patrolEnergyCost);
        public void ApplyRepairEnergyLoss() => ConsumeBattery(_repairEnergyCost);
        
        public void ConsumeEnergyByDistance(float distanceTraveled)
        {
            // Drain power relative to the translation matrix traversal offsets calculated over time
            ConsumeBattery(distanceTraveled * _energyConsumptionRate);
        }

        #endregion


        #region Locomotion Control Layer

        public void MoveTo(Vector3 destination)
        {
            // Engage the pathfinding hardware agent to target the requested spatial vector coordinates
            if (!_navMesh.isOnNavMesh) return;

            _navMesh.isStopped = false;
            _navMesh.updatePosition = true; 
            _navMesh.updateRotation = true;

            _navMesh.SetDestination(destination);
        }

        public void StopMoving()
        {
            // Kill movement vectors immediately to freeze translation updates securely
            if (!_navMesh.isOnNavMesh) return;

            _navMesh.isStopped = true;
            _navMesh.velocity = Vector3.zero;
        }

        public bool HasReachedDestination(float buffer)
        {
            // Compare range vectors against stopping thresholds to determine execution arrival states
            if (!_navMesh.isOnNavMesh) return true;

            return !_navMesh.pathPending && _navMesh.remainingDistance <= _navMesh.stoppingDistance + buffer;
        }

        #endregion


        #region Blackboard Data Serialization

        public Vector3 GetCurrentTargetPosition()
        {
            // Query the tracking position vector assigned for the current active maintenance task
            if (behaviorAgent.GetVariable<Vector3>("TargetPosition", out var targetVar))
                return targetVar.Value;
                
            return Vector3.zero;
        }

        public List<GameObject> GetWaypoints()
        {
            // Attempt to retrieve a pre-compiled reference array list out of memory caches
            bool hasList = behaviorAgent.GetVariable<List<GameObject>>("Waypoints", out var savedList);

            // Return immediately if the references are already parsed and stored inside the collection
            if (hasList && savedList.Value?.Count > 0)
                return savedList.Value;

            // Compile spatial waypoint references using target identifier tags if memory is empty
            if (behaviorAgent.GetVariable<string>("WaypointTag", out var tagVar))
            {
                // Discover target transforms inside the hierarchy containing the specified tag string
                GameObject[] WaypointFound = GameObject.FindGameObjectsWithTag(tagVar.Value);
                
                // Sort array elements lexically by object name to ensure chronological route execution order
                Array.Sort(WaypointFound, (a, b) => string.Compare(a.name, b.name));
                
                // Package the sorted data collection arrays back into a linear sequence list
                List<GameObject> list = new List<GameObject>(WaypointFound);
                
                // Update graph property contexts with the parsed array references for persistent tracking
                if (savedList != null) savedList.Value = list;
                
                return list;
            }
            
            return null;
        }

        public void SetTargetPosition(Vector3 position)
        {
            // Update internal navigation targets and flag task requirement structures on properties
            if (position == Vector3.zero) return;

            behaviorAgent.SetVariableValue("TargetPosition", position);
            behaviorAgent.SetVariableValue("IssueDetected?", true);
        }

        public GameObject GetWaypointCharger()
        {
            // Return the reference pointer indicating the station position location transform
            if (behaviorAgent.GetVariable<GameObject>("WaypointCharger", out var variable))
                return variable.Value;

            return null;
        }

        // Wipe priority target properties to return structural states to idle/patrol loops
        public void ClearTarget() => behaviorAgent.SetVariableValue("IssueDetected?", false);

        #endregion
    }
}