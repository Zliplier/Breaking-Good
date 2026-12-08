using System;
using UnityEngine.UI;
using Zlipacket.Core.Blackboard;
using Zlipacket.Core.HSM;
using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;
using Zlipacket.Core.UI.Canvas;

namespace Gameplay.Scene
{
    public class TitleScene : Singleton<TitleScene>
    {
        public Button newGameButton;
        public Button continueButton;
        public Button settingsButton;
        public Button creditsButton;

        public Button returnSettings;
        public Button returnCredits;

        public PanelLayerManager panelLayerManager;
        public float transitionSpeed = 5f;

        private StateMachine<TitleScene> stateMachine;

        public override void Awake()
        {
            base.Awake();
            
            newGameButton?.onClick.AddListener(NewGame);
            continueButton?.onClick.AddListener(Continue);
            settingsButton?.onClick.AddListener(Settings);
            creditsButton?.onClick.AddListener(Credits);
            
            returnSettings?.onClick.AddListener(Menu);
            returnCredits?.onClick.AddListener(Menu);

            stateMachine = new StateMachine<TitleScene>(this);

            stateMachine.AddState<TitleMenu>();
            stateMachine.AddState<TitleSettings>();
            stateMachine.AddState<TitleCredits>();
            
            
        }

        private void Start()
        {
            if (!BlackboardManager.Instance.GetBlackboardKey<bool>(BlackboardManager.PLAYER_SAVE_BOARD, "Initialize"))
                continueButton.interactable = false;
            stateMachine.Start<TitleMenu>();
        }

        public void NewGame()
        {
            BlackboardManager.Instance.SetBlackboardValue<bool>(BlackboardManager.PLAYER_SAVE_BOARD, "Initialize", true);
            SceneManager.Instance.LoadScene("LevelScene");
        }

        public void Continue()
        {
            SceneManager.Instance.LoadScene("LevelScene");
        }

        public void Menu() => stateMachine.ChangeState<TitleMenu>();
        public void Settings() => stateMachine.ChangeState<TitleSettings>();
        public void Credits() => stateMachine.ChangeState<TitleCredits>();
    }
    
    public class TitleMenu : State<TitleScene>
    {
        PanelLayer panel => Owner.panelLayerManager.GetLayer("Menu");
        
        public override void OnEnter()
        {
            base.OnEnter();
            
            panel.Show(Owner.transitionSpeed);
            panel.SetInteractableState(true);
        }

        public override void OnExit()
        {
            base.OnExit();
            
            panel.Hide(Owner.transitionSpeed);
            panel.SetInteractableState(false);
        }
    }

    public class TitleSettings : State<TitleScene>
    {
        PanelLayer panel => Owner.panelLayerManager.GetLayer("Settings");
        
        public override void OnEnter()
        {
            base.OnEnter();
            
            panel.Show(Owner.transitionSpeed);
            panel.SetInteractableState(true);
        }

        public override void OnExit()
        {
            base.OnExit();
            
            panel.Hide(Owner.transitionSpeed);
            panel.SetInteractableState(false);
        }
    }
    
    public class TitleCredits : State<TitleScene>
    {
        PanelLayer panel => Owner.panelLayerManager.GetLayer("Credits");
        
        public override void OnEnter()
        {
            base.OnEnter();
            
            panel.Show(Owner.transitionSpeed);
            panel.SetInteractableState(true);
        }

        public override void OnExit()
        {
            base.OnExit();
            
            panel.Hide(Owner.transitionSpeed);
            panel.SetInteractableState(false);
        }
    }
}