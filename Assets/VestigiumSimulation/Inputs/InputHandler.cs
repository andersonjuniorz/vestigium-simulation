using UnityEngine;
using UnityEngine.InputSystem;
using VestigiumSim.Core;

namespace VestigiumSim.Inputs
{
    public class InputHandler : MonoBehaviour
{
    private enum EstadoInput
    {
        Bloqueado,          
        ApenasConfirmacao,  
        Liberado            
    }

    private EstadoInput _estadoAtual = EstadoInput.Bloqueado;

    private void OnEnable()
    {
        EventManager.AoAguardarConfirmacao += MudarParaApenasConfirmacao;
        EventManager.AoIniciarSimulacao += MudarParaLiberado;
    }

    private void OnDisable()
    {
        EventManager.AoAguardarConfirmacao -= MudarParaApenasConfirmacao;
        EventManager.AoIniciarSimulacao -= MudarParaLiberado;
    }

    private void MudarParaApenasConfirmacao() => _estadoAtual = EstadoInput.ApenasConfirmacao;
    private void MudarParaLiberado() => _estadoAtual = EstadoInput.Liberado;


    public void OnStartSimulation(InputAction.CallbackContext context)
    {
        if (context.performed && _estadoAtual == EstadoInput.ApenasConfirmacao)
        {
            EventManager.DispararInicioSimulacao();
        }
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (context.performed && _estadoAtual == EstadoInput.Liberado)
        {
            EventManager.DispararPause();
        }
    }

    public void OnTelemetry(InputAction.CallbackContext context)
        {
            if (context.performed && _estadoAtual == EstadoInput.Liberado)
            {
                EventManager.DispararAlternarTelemetria(); 
            }
        }
    }
}