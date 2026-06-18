// =====================================================================================
// COMPONENT: SceneLoader.cs
// DESCRIPTION: Static scene management processor. Handles asynchronous loading 
//              pipelines using intermediate state buffering and cross-platform exit routines.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VestigiumSim.Loading
{
    // Static engine layer controlling background scene transitions and memory context saving
    public static class SceneLoader
    {
        public enum MyScenes
        {
            Lvl_MainMenu,
            Lvl_Loading,
            Lvl_Usina,
        }

        public static void GoToSceneAsync(MyScenes SceneName)
        {
            // Cache the upcoming target scene string inside persistent metadata storage
            PlayerPrefs.SetString("SCENE_TO_LOAD", SceneName.ToString());
            PlayerPrefs.Save();

            // Intercept direct load routines by initializing the intermediate tracking scene
            SceneManager.LoadScene(MyScenes.Lvl_Loading.ToString());
        }
        
        public static void GameExit()
        {
            // Halt simulation execution loops depending on the deployment runtime layer
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        public static void GoToLvlMainMenu() => GoToSceneAsync(MyScenes.Lvl_MainMenu);
        public static void GoToLvlUsina() => GoToSceneAsync(MyScenes.Lvl_Usina);
    }
}