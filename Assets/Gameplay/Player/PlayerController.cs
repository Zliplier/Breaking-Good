using System;
using Gameplay.Player.PlayerState;
using UnityEngine;
using Zlipacket.Core.HSM;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Player
{
    public class PlayerController : Singleton<PlayerController>
    {
        [field: SerializeField] public GameObject pawn { get; private set; }
        
        [field: SerializeField] public PlayerMovement playerMovement { get; private set; }
        [field: SerializeField] public PlayerInteractor playerInteractor { get; private set; }
        [field: SerializeField] public PlayerInventory playerInventory { get; private set; }
        [field: SerializeField] public PlayerStealth PlayerStealth { get; private set; }
        [field: SerializeField] public PlayerAnimator playerAnimator { get; private set; }
        
        private StateMachine<PlayerController> stateMachine;

        public override void Awake()
        {
            base.Awake();

            stateMachine = new StateMachine<PlayerController>(this);
            
            // States
            stateMachine.AddState<PlayerIdle>();
            stateMachine.AddState<PlayerMove>();
            stateMachine.AddState<PlayerHide>();
            stateMachine.AddState<PlayerSteal>();
            stateMachine.AddState<PlayerFail>();
            
            // Transition
            stateMachine.AddAnyTrigger<PlayerHide>("Hide");
            stateMachine.AddAnyTrigger<PlayerIdle>("Show");
            stateMachine.AddAnyTrigger<PlayerSteal>("Steal");
            stateMachine.AddAnyTrigger<PlayerFail>("Fail");
            
            stateMachine.Start<PlayerIdle>();
        }

        private void Update()
        {
            stateMachine.Tick(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            stateMachine.FixedTick();
        }

        private void LateUpdate()
        {
            stateMachine.LateTick();
        }

        public void Hide() => stateMachine.Fire("Hide");
        public void Show() => stateMachine.Fire("Show");
        public void Steal() => stateMachine.Fire("Steal");
    }
}