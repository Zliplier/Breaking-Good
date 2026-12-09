using System;
using UnityEngine;
using UnityEngine.UI;
using Zlipacket.Core.Scene;
using Zlipacket.Core.UI;

namespace Gameplay.Scene
{
    public class LevelButton : MonoBehaviour
    {
        public int level = 0;
        
        public StarDisplay starDisplay;
        public Button button;

        private void Awake()
        {
            button?.onClick.AddListener(Click);
        }

        private void Start()
        {
            if (level < 0)
                return;
            
            starDisplay?.Show(GameManager.Instance.GetScore(level), false);
        }
        
        public void Click()
        {
            GameManager.Instance.currentLevel = level;
            SceneManager.Instance.LoadScene(GameManager.LEVEL_FORMAT + level + "Scene");
        }
    }
}