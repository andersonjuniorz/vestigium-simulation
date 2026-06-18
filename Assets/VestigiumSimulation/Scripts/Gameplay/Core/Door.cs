// =====================================================================================
// COMPONENT: Door.cs
// DESCRIPTION: Manages automated sliding doors. Handles proximity detection via triggers 
//              and moves the door mesh using performance-friendly Coroutines.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System.Collections;
using UnityEngine;

namespace VestigiumSim.Environment
{
    // Automated door component that opens when navigation agents are inside its trigger zone.
    public class Door : MonoBehaviour
    {
        private const string AgentTag = "Player";

        [Header("References")]
        [SerializeField] private GameObject _door;

        [Header("Movement Settings")]
        [SerializeField] private float _slideDistance = 2.5f;
        [SerializeField] private float _slideSpeed = 5f;

        private float _closedX;
        private float _openX;
        private int _agentsInside;
        
        private Coroutine _movementCoroutine;

        private float TargetX => _agentsInside > 0 ? _openX : _closedX;

        private void Start()
        {
            if (_door == null)
            {
                #if UNITY_EDITOR
                Debug.LogWarning("Door mesh reference is missing! Disabling component.", this);
                #endif
                enabled = false;
                return;
            }

            // Establish the initial sliding boundaries on the local X axis
            _closedX = _door.transform.localPosition.x;
            _openX = _closedX + _slideDistance;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(AgentTag))
            {
                _agentsInside++;
                UpdateDoorState();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(AgentTag))
            {
                _agentsInside = Mathf.Max(0, _agentsInside - 1);
                UpdateDoorState();
            }
        }

        private void UpdateDoorState()
        {
            // Stop any ongoing movement routine to prevent conflicting calculations
            if (_movementCoroutine != null) 
                StopCoroutine(_movementCoroutine);
            
            // Start an isolated movement loop, avoiding the generic Update lifecycle
            _movementCoroutine = StartCoroutine(MoveDoorRoutine());
        }

        private IEnumerator MoveDoorRoutine()
        {
            // Run the translation loop only until the local position reaches the target
            while (!Mathf.Approximately(_door.transform.localPosition.x, TargetX))
            {
                Vector3 currentPos = _door.transform.localPosition;
                
                // Calculate the incremental step exclusively on the X axis
                currentPos.x = Mathf.MoveTowards(currentPos.x, TargetX, _slideSpeed * Time.deltaTime);
                
                // Update the local transform position coordinates back to the engine
                _door.transform.localPosition = currentPos;

                // Yield control back to Unity until the next frame update
                yield return null;
            }
        }
    }
}