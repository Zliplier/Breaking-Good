using System;
using UnityEngine.UI;
using Zlipacket.Core.Tools.Utilities;
using Zlipacket.Core.UI;

namespace Gameplay.Scene
{
    public class EndManager : Singleton<EndManager>
    {
        public Button returnButton;
        public Button retryButton;
        public StarDisplay starDisplay;
        
        private void Start()
        {
            
            
            PauseManager.Instance.Pause();
        }

        public void Return()
        {
            
        }

        public void Retry()
        {
            
        }
    }
}