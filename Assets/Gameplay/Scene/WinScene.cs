using System;
using Gameplay.Player;
using UnityEngine.UI;
using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;
using Zlipacket.Core.UI;
using Zlipacket.Core.UI.Canvas;


namespace Gameplay.Scene
{
    public class WinScene : Singleton<WinScene>
    {
        public Button returnButton;
        public Button retryButton;
        public Button nextButton;
        public StarDisplay starDisplay;

        public PanelLayerManager panelManager;
        
        private void Start()
        {
            PauseManager.Instance.Pause();
            
            returnButton.onClick.AddListener(Return);
            retryButton.onClick.AddListener(Retry);
            nextButton.onClick.AddListener(Next);
            
            int score = HeistScene.Instance.heistScore;
            if (score >= 0)
                starDisplay?.Show(score);
            
            if (GameManager.Instance.currentLevel + 1 > GameManager.Instance.maxLevel)
                nextButton.gameObject.SetActive(false);
        }

        public void Return()
        {
            PauseManager.Instance.Resume();
            PlayerManager.Instance.RemovePlayer();
            SceneManager.Instance.UnloadScene("WinScene");
            SceneManager.Instance.LoadScene("LevelScene");
        }

        public void Retry()
        {
            PauseManager.Instance.Resume();
            PlayerManager.Instance.RemovePlayer();
            SceneManager.Instance.UnloadScene("WinScene");
            SceneManager.Instance.LoadScene(SceneManager.Instance.currentScene);
        }

        public void Next()
        {
            PauseManager.Instance.Resume();
            PlayerManager.Instance.RemovePlayer();
            SceneManager.Instance.UnloadScene("WinScene");
            GameManager.Instance.NextLevel();
        }
    }
}