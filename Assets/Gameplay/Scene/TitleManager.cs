using System;
using UnityEngine.UI;
using Zlipacket.Core.Blackboard;
using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Scene
{
    public class TitleManager : Singleton<TitleManager>
    {
        public Button newGameButton;
        public Button continueButton;

        public override void Awake()
        {
            base.Awake();
            newGameButton?.onClick.AddListener(NewGame);
            continueButton?.onClick.AddListener(Continue);
        }

        private void Start()
        {
            if (!BlackboardManager.Instance.GetBlackboardKey<bool>(BlackboardManager.PLAYER_SAVE_BOARD, "Initialize"))
                continueButton.interactable = false;
        }

        public void NewGame()
        {
            BlackboardManager.Instance.SetBlackboardKey<bool>(BlackboardManager.PLAYER_SAVE_BOARD, "Initialize", true);
            SceneManager.Instance.LoadScene("LevelScene");
        }

        public void Continue()
        {
            SceneManager.Instance.LoadScene("LevelScene");
        }
    }
}