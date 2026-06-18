// =====================================================================================
// COMPONENT: CoreHub.cs
// DESCRIPTION: Central system hub acting as a Service Locator for the plant level
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Priority;

namespace VestigiumSim.Core
{
    // Central service locator providing structural access to the main robot and managers.
    public class CoreHub : MonoBehaviour
    {
        public static CoreHub Instance { get; private set; }

        [Header("Global References")]
        public VestigiumRobot RoboCentral;
        public TaskManager taskManager;

        private void Awake()
        {
            // Enforce single-instance lifetime constraints across the active scene domain
            if (Instance == null) 
                Instance = this;
            else 
                Destroy(gameObject);
        }

        private void OnDestroy()
        {
            // Reset the static reference pointer cleanly when the scene unloads
            if (Instance == this) 
                Instance = null;
        }
    }
}