// =====================================================================================
// COMPONENT: CameraHeadBob.cs
// DESCRIPTION: Simulates a head bobbing effect for the camera based on agent velocity.
//              Applies smoothing to filter out NavMesh translation jitter artifacts.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using UnityEngine.AI;

public class CameraHeadBob : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private NavMeshAgent agent;
    private Camera _cam;

    [Header("Bob Settings")]
    [SerializeField] private float walkingBobSpeed = 14f;
    [SerializeField] private float bobXAmount = 0.05f; 
    [SerializeField] private float bobYAmount = 0.05f; 

    [Header("Jitter Smoothing")]
    [SerializeField] private float cameraSmoothSpeed = 15f;

    private float timer = 0f;
    private Vector3 midpoint;
    private Vector3 targetLocalPosition;

    void Start()
    {
        _cam = Camera.main;
        
        if (_cam != null)
        {
            midpoint = _cam.transform.localPosition;
            targetLocalPosition = midpoint;
        }
    }

    void LateUpdate()
    {
        if (_cam == null) return;

        // Calculate the target position coordinate offsets (with or without head bobbing)
        if (agent != null && agent.velocity.magnitude > 0.1f)
        {
            timer += Time.deltaTime * walkingBobSpeed;

            // Generate Lissajous pattern interpolation for horizontal and vertical sway
            float newX = midpoint.x + Mathf.Sin(timer / 2) * bobXAmount;
            float newY = midpoint.y + Mathf.Abs(Mathf.Sin(timer)) * bobYAmount;

            targetLocalPosition = new Vector3(newX, newY, midpoint.z);
        }
        else
        {
            timer = 0f;
            targetLocalPosition = midpoint;
        }

        // Apply a linear interpolation (Lerp) to the camera's relative local space position.
        // This acts as a physical shock absorber, dampening micro-stutter anomalies from the NavMesh.
        _cam.transform.localPosition = Vector3.Lerp(
            _cam.transform.localPosition, 
            targetLocalPosition, 
            Time.deltaTime * cameraSmoothSpeed
        );
    }
}