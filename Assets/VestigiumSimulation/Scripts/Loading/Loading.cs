// =====================================================================================
// COMPONENT: Loading.cs
// DESCRIPTION: UI interface controller managing the asynchronous background level 
//              loading sequence, memory purging, and filler execution timers.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

namespace VestigiumSim.Loading
{
    // Execution layer managing background asset thread staging and fill percentage UI updates
    public class Loading : MonoBehaviour
    {
        public TextMeshProUGUI PercentText; 
        public Image foregroundImage; 


        void Awake()
        {
            // Ensure the loading sequence operates at normal time parameters,
            // reverting any active timescale pauses inherited from prior level domains
            Time.timeScale = 1f;           
        }

        void Start()
        {
            // Retrieve target scene metadata from storage, fallback to main menu if data is corrupted or null.
            // Instantly overwrite key cache entry back to menu default to handle edge case system lockups securely
            string sceneName = PlayerPrefs.GetString("SCENE_TO_LOAD", SceneLoader.MyScenes.Lvl_MainMenu.ToString());
            PlayerPrefs.SetString("SCENE_TO_LOAD", SceneLoader.MyScenes.Lvl_MainMenu.ToString());
            PlayerPrefs.Save();

            // Clear display components down to absolute zero baselines before launching operations
            foregroundImage.fillAmount = 0;
            PercentText.text = "0%";

            // Fire up background resource stream parsing sequence coroutine
            StartCoroutine(LoadSceneAsync(sceneName));
        }

        public static void LoadScene(string sceneName)
        {
            // Inject a distinct target identifier string directly into the persistent cache system
            PlayerPrefs.SetString("SCENE_TO_LOAD", sceneName);
            PlayerPrefs.Save();

            // Transition directly into the intermediate staging scene loader layout
            SceneManager.LoadScene(SceneLoader.MyScenes.Lvl_Loading.ToString());
        }

        IEnumerator LoadSceneAsync(string sceneName)
        {
            // Evacuate stale allocation handles out of the heap before mounting heavy binary data assets
            System.GC.Collect();
            Resources.UnloadUnusedAssets();

            // Spawn background parsing threads to prepare operational level entities asynchronously
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

            while (!asyncLoad.isDone)
            {
                // Format progress parameters to whole integer string values for readability metrics
                PercentText.text = (asyncLoad.progress * 100).ToString("N0") + "%";

                // Map fractional operation milestones linearly to slider fill values
                foregroundImage.fillAmount = asyncLoad.progress;

                yield return null;
            }
        }
    }
}