// =====================================================================================
// COMPONENT: TelemetryManager.cs
// DESCRIPTION: Core UI manager handling diagnostic data streams and simulation
//              sabotage interface hooks for nuclear plant components.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using TMPro;
using UnityEngine.UI;

using VestigiumSim.Core;
using VestigiumSim.Issues;
using VestigiumSim.Machines;

public class TelemetryManager : MonoBehaviour
{
    [Header("Telemetry UI Elements")]
    public TextMeshProUGUI fpsText;    
    public TextMeshProUGUI framesText; 

    [Header("Agent Status UI Elements")]
    public TextMeshProUGUI actionText;
    public TextMeshProUGUI batteryText;
    public TextMeshProUGUI tasksText;

    [Header("Sabotage Panel Inputs")]
    public Toggle rpvToggle;
    public TMP_InputField reactorInput;
    public TMP_InputField pumpInput;
    public TMP_InputField vaporInput;
    public TMP_InputField dieselInput;

    [Header("Plant Machine Scene References")]
    public Issue rpvMachine; 
    public Issue reactorMachine;
    public Issue vaporMachine;  
    public Issue dieselMachine; 
    public Issue pumpMachine;   
    
    // Component script reference caches downstream from Issue base class
    private ReatorNuclear _reatorScript;
    private GeradorDeVapor _vaporScript;
    private GeradoresDiesel _dieselScript;
    private BombaDeRefrigeracao _pumpScript;

    private VestigiumRobot _robot;
    private float _deltaTime = 0.0f;

    public static TelemetryManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        _robot = CoreHub.Instance.RoboCentral;

        InitializeMachines();
        ConfigurarEventosDeSabotagem();
    }

    // Resolve polymorphic inheritance downcasts and fetch baseline machine configurations
    private void InitializeMachines()
    {
        // Extract Nuclear Reactor subsystem and sync baseline leak rates
        if (reactorMachine != null)
        {
            _reatorScript = reactorMachine as ReatorNuclear;
            if (_reatorScript != null && reactorInput != null)
                reactorInput.text = _reatorScript.taxaVazamento.ToString();
        }

        // Extract Steam Generator subsystem and sync baseline pressure escalation rates
        if (vaporMachine != null)
        {
            _vaporScript = vaporMachine as GeradorDeVapor;
            if (_vaporScript != null && vaporInput != null)
                vaporInput.text = _vaporScript.pressureIncreaseRate.ToString();
        }

        // Extract Emergency Diesel Generator subsystem and sync thermal generation variables
        if (dieselMachine != null)
        {
            _dieselScript = dieselMachine as GeradoresDiesel;
            if (_dieselScript != null && dieselInput != null)
                dieselInput.text = _dieselScript.heatRate.ToString();
        }

        // Extract Core Cooling Pump subsystem and sync baseline fluid decay velocities
        if (pumpMachine != null)
        {
            _pumpScript = pumpMachine as BombaDeRefrigeracao;
            if (_pumpScript != null && pumpInput != null)
                pumpInput.text = _pumpScript.leakSpeed.ToString();
        }
    }

    void Update()
    {
        CalcularDesempenho();
        AtualizarStatusDoAgente();
        SincronizarPainelVisual();
    }

    // Process unscaled timing increments to compute frame rate performance independent of Time.timeScale
    private void CalcularDesempenho()
    {
        _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;
        float fps = 1.0f / _deltaTime;
        float ms = _deltaTime * 1000.0f;
        
        if (fpsText != null) fpsText.text = Mathf.Ceil(fps).ToString();
        if (framesText != null) framesText.text = $"{ms:F1} ms";
    }

    // Query behavior state parameters directly out of the robot's active memory cells
    private void AtualizarStatusDoAgente()
    {
        if (_robot != null && CoreHub.Instance.taskManager != null)
        {
            if (batteryText != null) 
                batteryText.text = $"{_robot.GetBatteryLevel():F0}%";
            
            if (tasksText != null) 
                tasksText.text = CoreHub.Instance.taskManager.GetPendingIssuesCount().ToString();
        }
    }

    // Continuous interface property synchronizer tracking state mutations triggered outside the UI layout
    private void SincronizarPainelVisual()
    {
        // Reactor Pressure Vessel (RPV) state integration
        if (rpvToggle != null && rpvMachine != null)
        {
            if (rpvToggle.isOn != rpvMachine.hasIssue) 
                rpvToggle.SetIsOnWithoutNotify(rpvMachine.hasIssue);
        }

        // Nuclear Reactor parameter synchronization
        if (_reatorScript != null && reactorInput != null)
        {
            if (!reactorMachine.hasIssue && !reactorInput.isFocused)
            {
                string taxaAtual = _reatorScript.taxaVazamento.ToString();
                if (reactorInput.text != taxaAtual) reactorInput.text = taxaAtual;
            }
        }

        // Steam Generator parameter synchronization
        if (_vaporScript != null && vaporInput != null)
        {
            if (!vaporMachine.hasIssue && !vaporInput.isFocused)
            {
                string taxaAtual = _vaporScript.pressureIncreaseRate.ToString();
                if (vaporInput.text != taxaAtual) vaporInput.text = taxaAtual;
            }
        }

        // Diesel Generator parameter synchronization
        if (_dieselScript != null && dieselInput != null)
        {
            if (!dieselMachine.hasIssue && !dieselInput.isFocused)
            {
                string taxaAtual = _dieselScript.heatRate.ToString();
                if (dieselInput.text != taxaAtual) dieselInput.text = taxaAtual;
            }
        }

        // Cooling Pump parameter synchronization
        if (_pumpScript != null && pumpInput != null)
        {
            if (!pumpMachine.hasIssue && !pumpInput.isFocused)
            {
                string taxaAtual = _pumpScript.leakSpeed.ToString();
                if (pumpInput.text != taxaAtual) pumpInput.text = taxaAtual;
            }
        }
    }

    // Register callback validation routines for user manipulation of input parameters
    private void ConfigurarEventosDeSabotagem()
    {
        // RPV UI interaction hooks
        if (rpvToggle != null && rpvMachine != null)
        {
            rpvToggle.onValueChanged.AddListener((bool isOn) => 
            {
                if (isOn && !rpvMachine.hasIssue) rpvMachine.TriggerIssue();
                else if (!isOn && rpvMachine.hasIssue) rpvMachine.Fix(); 
            });
        }

        // Nuclear Reactor numerical simulation modifiers
        if (reactorInput != null && _reatorScript != null)
        {
            reactorInput.onEndEdit.AddListener((string valorDigitado) => 
            {
                if (float.TryParse(valorDigitado, out float novaTaxa))
                {
                    _reatorScript.taxaVazamento = novaTaxa;
                    _reatorScript.TriggerIssue(); 
                }
                else
                {
                    reactorInput.text = _reatorScript.taxaVazamento.ToString();
                }
            });
        }

        // Steam Generator numerical simulation modifiers
        if (vaporInput != null && _vaporScript != null)
        {
            vaporInput.onEndEdit.AddListener((string valorDigitado) => 
            {
                if (float.TryParse(valorDigitado, out float novaTaxa))
                {
                    Debug.Log($"[Sabotage] SG pressure state modified to: {novaTaxa}");
                    _vaporScript.pressureIncreaseRate = novaTaxa;
                    _vaporScript.TriggerIssue(); 
                }
                else
                {
                    Debug.LogWarning("Invalid float context supplied to SG panel.");
                    vaporInput.text = _vaporScript.pressureIncreaseRate.ToString();
                }
            });
        }

        // Emergency Diesel Generator numerical simulation modifiers
        if (dieselInput != null && _dieselScript != null)
        {
            dieselInput.onEndEdit.AddListener((string valorDigitado) => 
            {
                if (float.TryParse(valorDigitado, out float novaTaxa))
                {
                    Debug.Log($"[Sabotage] Diesel thermal generation index modified to: {novaTaxa}");
                    _dieselScript.heatRate = novaTaxa;
                    _dieselScript.TriggerIssue(); 
                }
                else
                {
                    Debug.LogWarning("Invalid float context supplied to Diesel panel.");
                    dieselInput.text = _dieselScript.heatRate.ToString();
                }
            });
        }

        // Cooling Pump numerical simulation modifiers
        if (pumpInput != null && _pumpScript != null)
        {
            pumpInput.onEndEdit.AddListener((string valorDigitado) => 
            {
                if (float.TryParse(valorDigitado, out float novaTaxa))
                {
                    Debug.Log($"[Sabotage] Pump cooling decay velocity modified to: {novaTaxa}");
                    _pumpScript.leakSpeed = novaTaxa;
                    _pumpScript.TriggerIssue(); 
                }
                else
                {
                    Debug.LogWarning("Invalid float context supplied to Cooling Pump panel.");
                    pumpInput.text = _pumpScript.leakSpeed.ToString();
                }
            });
        }
    }
}