// =====================================================================================
// COMPONENT: Issue.cs
// DESCRIPTION: Abstract base class representing an environmental flaw or trace area 
//              that expands over time and can be detected and resolved.
// DEVELOPER: Anderson da Silva nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Interface;

namespace VestigiumSim.Issues
{
    [RequireComponent(typeof(SphereCollider))]
    public abstract class Issue : MonoBehaviour, ISensorTrace
    {
        [Header("Identification")]
        public IssueType issueType;
        public int priority = 5;
        public GameObject waypointRepair;

        [Header("Visual Feedback (Build)")]
        [Tooltip("Arraste uma esfera 3D sem collider com material transparente aqui")]
        public Transform visualSphere;

        [HideInInspector]
        public bool hasIssue = false;

        [Header("Trace Mechanics")]
        public SphereCollider sensor;

        [Tooltip("Tamanho máximo da esfera")]
        public float maxSphereRadius = 10f;

        [Tooltip("Velocidade de expansão")]
        public float expansionRate = 0.5f;

        public event System.Action OnIssueFixed;

        #region Interface

        public IssueType Type => issueType;

        public int Urgency => priority;

        public GameObject RepairTarget => waypointRepair != null ? waypointRepair : gameObject;

        #endregion

        #region Unity Lifecycle

        protected virtual void Awake()
        {
            // Automatic lookup for the required core SphereCollider component
            sensor ??= GetComponent<SphereCollider>();

            // Configure safety and initial settings for the sensor component
            if (sensor != null)
            {
                sensor.isTrigger = true;
                sensor.radius = 0f;
            }

            // Secure search for the visual sphere feedback object by name
            if (visualSphere == null)
            {
                Transform found = transform.Find("visualSphere");
                if (found != null) visualSphere = found;
            }

            ResetVisuals();
        }

        #endregion

        #region Behavior

        protected virtual void Update()
        {
            // Disable all mechanical and visual logic if there is no active issue
            if (!hasIssue)
            {
                ResetVisuals();
                return;
            }

            // Enable visual sphere feedback when the machine problem starts
            if (visualSphere != null && !visualSphere.gameObject.activeSelf)
            {
                visualSphere.gameObject.SetActive(true);
            }

            // Handle the smooth expansion of the detection sensor area over time
            if (sensor != null)
            {
                sensor.radius += expansionRate * Time.deltaTime;

                float maxRadius = maxSphereRadius * 0.5f;
                sensor.radius = Mathf.Clamp(sensor.radius, 0f, maxRadius);
            }

            SyncVisualScale();
        }

        private void SyncVisualScale()
        {
            if (visualSphere == null || sensor == null) return;

            float diameter = sensor.radius * 2f;
            visualSphere.localScale = Vector3.one * diameter;
        }

        private void ResetVisuals()
        {
            if (sensor != null) sensor.radius = 0f;

            if (visualSphere != null)
            {
                visualSphere.localScale = Vector3.zero;
                if (visualSphere.gameObject.activeSelf) visualSphere.gameObject.SetActive(false);
            }
        }

        #endregion

        #region Actions

        public virtual void TriggerIssue()
        {
            hasIssue = true;
        }

        public void Fix()
        {
            ResetMachine();
        }

        public virtual void ResetMachine()
        {
            hasIssue = false;

            ResetVisuals();
            OnIssueFixed?.Invoke();

            #if UNITY_EDITOR
            Debug.Log($"[SYSTEM] {gameObject.name} has been reset.");
            #endif
        }

        #endregion
    }
}