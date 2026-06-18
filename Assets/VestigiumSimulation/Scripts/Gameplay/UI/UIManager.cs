// =====================================================================================
// PROJECT: vestigium_simulation
// COMPONENT: UIManager.cs
// DESCRIPTION: Manages UI panels, simulation pause states, and cursor visibility.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using VestigiumSim.Core;

namespace VestigiumSim.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        [Header("Panels")]
        public GameObject instructionsPanel;
        public GameObject welcomePanel;
        public GameObject pausePanel;
        public GameObject telemetryPanel;

        [Header("Status")]
        public bool isAtStart = true; 
        public bool canPause = false; 

        private void Awake() 
        {
            Instance = this;

            // Freezes the simulation time at the very beginning
            // This ensures that the simulation does not start running until the user has interacted with the UI
            Time.timeScale = 0f; 
        }

        private void OnEnable()
        {
            // Subscribes to core simulation events
            EventManager.AoIniciarSimulacao += OnGameStart;
            EventManager.AoAlternarTelemetria += AlternateTelemetry;
            EventManager.AoPausar += TogglePause;
        }

        private void OnDisable()
        {
            // Unsubscribes from core simulation events to avoid memory leaks
            EventManager.AoIniciarSimulacao -= OnGameStart;
            EventManager.AoAlternarTelemetria -= AlternateTelemetry;
            EventManager.AoPausar -= TogglePause;
        }

        // Closes the initial instructions screen
        public void CloseInstructions()
        {
            instructionsPanel.SetActive(false);

            if (isAtStart)
            {
                welcomePanel.SetActive(true);
                EventManager.DispararAguardarConfirmacao(); 
            }
            else
            {
                canPause = true;
                Time.timeScale = 1f; 
                ActiveCursor(false);
            }
        }

        // Triggered when the simulation officially starts
        private void OnGameStart()
        {
            isAtStart = false; 
            canPause = true; 

            welcomePanel.SetActive(false);
            
            Time.timeScale = 1f; 
            ActiveCursor(false);
        }

        // Toggles the pause state of the simulation
        public void TogglePause()
        {
            if (!canPause) return;

            bool isPausing = !pausePanel.activeSelf;
            
            pausePanel.SetActive(isPausing);
            telemetryPanel.SetActive(!isPausing);

            // Freezes time if pausing, resumes if unpausing
            Time.timeScale = isPausing ? 0f : 1f;
            ActiveCursor(isPausing);
        }

        // Toggles the telemetry panel visibility
        public void AlternateTelemetry()
        {
            if (telemetryPanel == null || !canPause) return;

            bool isOpening = !telemetryPanel.activeSelf;
            
            telemetryPanel.SetActive(isOpening);
            pausePanel.SetActive(false);

            Time.timeScale = 1f; 
            ActiveCursor(isOpening); 
        }

        // Directly opens the telemetry panel
        public void OpenTelemetry()
        {
            if (telemetryPanel == null || !canPause) return;

            telemetryPanel.SetActive(true);
            pausePanel.SetActive(false);

            Time.timeScale = 1f;
            ActiveCursor(true);
        }

        // Directly closes the telemetry panel
        public void CloseTelemetry()
        {
            if (telemetryPanel == null) return;

            telemetryPanel.SetActive(false);

            Time.timeScale = 1f;
            ActiveCursor(false);
        }

        // Helper method to control mouse cursor state and lock mode
        private void ActiveCursor(bool state)
        {
            Cursor.visible = state;
            Cursor.lockState = state ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }
}