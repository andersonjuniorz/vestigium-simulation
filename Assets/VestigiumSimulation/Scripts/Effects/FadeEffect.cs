// =====================================================================================
// COMPONENT: FadeEffect.cs
// DESCRIPTION: Manages visual screen transitions (fade in/out). Uses unscaled time
//              to ensure transitions work correctly even when the simulation is paused.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace VestigiumSim.Effects
{
    // Screen fade effect controller utilizing UI Image interpolation.
    public class FadeEffect : MonoBehaviour
    {
        public static FadeEffect Instancia { get; private set; }

        [Header("Settings")]
        [SerializeField] private Image imagemFade;
        [SerializeField] private float tempoPadrao = 0.8f;
        [SerializeField] private float tempoDeEsperaInicial = 0.3f;

        private Coroutine _rotinaFadeAtual;

        private void Awake()
        {
            Instancia = this;

            if (imagemFade != null)
            {
                // Prevent the full-screen image component from blocking mouse pointer raycasts
                imagemFade.raycastTarget = false; 
                
                // Force the screen to start completely black during initialization
                Color initialColor = imagemFade.color;
                initialColor.a = 1f;
                imagemFade.color = initialColor;
            }
        }

        private IEnumerator Start()
        {
            // Use unscaled real time wait to prevent freezes if time scale is zero
            if (tempoDeEsperaInicial > 0f)
            {
                yield return new WaitForSecondsRealtime(tempoDeEsperaInicial);
            }

            // Automatically clear the screen to reveal the simulation setup
            FadeParaCena();
        }

        public void FadeParaPreto(float tempoOverride = -1f)
        {
            float duration = tempoOverride > 0 ? tempoOverride : tempoPadrao;
            IniciarFade(1f, duration);
        }

        public void FadeParaCena(float tempoOverride = -1f)
        {
            float duration = tempoOverride > 0 ? tempoOverride : tempoPadrao;
            IniciarFade(0f, duration);
        }

        private void IniciarFade(float alfaAlvo, float duracao)
        {
            if (imagemFade == null) return;

            // Interrupt any ongoing transition loop to prevent conflicting interpolations
            if (_rotinaFadeAtual != null)
            {
                StopCoroutine(_rotinaFadeAtual);
            }

            _rotinaFadeAtual = StartCoroutine(RotinaFade(alfaAlvo, duracao));
        }

        private IEnumerator RotinaFade(float alfaAlvo, float duracao)
        {
            Color currentColor = imagemFade.color;
            float initialAlpha = currentColor.a;
            float elapsedTime = 0f;

            while (elapsedTime < duracao)
            {
                // Track time independent of simulation speed to support pause menus
                elapsedTime += Time.unscaledDeltaTime; 
                
                currentColor.a = Mathf.Lerp(initialAlpha, alfaAlvo, elapsedTime / duracao);
                imagemFade.color = currentColor;
                
                yield return null; 
            }

            currentColor.a = alfaAlvo;
            imagemFade.color = currentColor;
        }
    }
}