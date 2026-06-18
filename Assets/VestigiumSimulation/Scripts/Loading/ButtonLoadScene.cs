// =====================================================================================
// COMPONENT: ButtonLoadScene.cs
// DESCRIPTION: UI component that bridges user canvas button click events 
//              with the global persistent SceneLoader management system.
// DEVELOPER: Anderson da Silva Nogueira Júnior
// =====================================================================================
using UnityEngine;

namespace VestigiumSim.Loading
{
    // Interactive interface controller processing scene transition click events
    public class ButtonLoadScene : MonoBehaviour
    {
        public void Btn_StartSim() => SceneLoader.GoToLvlUsina();
        public void Btn_BackToMenu() => SceneLoader.GoToLvlMainMenu();
        public void Btn_GameExit() => SceneLoader.GameExit();
    }
}