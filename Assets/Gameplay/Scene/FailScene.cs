using System;
using Gameplay.Player;
using UnityEngine.UI;
using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;
using Zlipacket.Core.UI;
using Zlipacket.Core.UI.Canvas;

namespace Gameplay.Scene
{
    public class FailScene : Singleton<FailScene>
    {
        public Button returnButton;
        public Button retryButton;

        public PanelLayerManager panelManager;
        
        private void Start()
        {
            PauseManager.Instance.Pause();
            
            returnButton.onClick.AddListener(Return);
            retryButton.onClick.AddListener(Retry);
        }

        public void Return()
        {
            PauseManager.Instance.Resume();
            PlayerManager.Instance.RemovePlayer();
            SceneManager.Instance.UnloadScene("FailScene");
            SceneManager.Instance.LoadScene("LevelScene");
        }

        public void Retry()
        {
            PauseManager.Instance.Resume();
            PlayerManager.Instance.RemovePlayer();
            SceneManager.Instance.UnloadScene("FailScene");
            SceneManager.Instance.LoadScene(SceneManager.Instance.currentScene);
        }
    }
}