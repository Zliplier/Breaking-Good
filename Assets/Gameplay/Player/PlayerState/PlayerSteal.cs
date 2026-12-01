using UnityEngine;
using Zlipacket.Core.HSM;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Player.PlayerState
{
    public class PlayerSteal : State<PlayerController>
    {
        private Timer timer;
        
        public override void OnEnter()
        {
            base.OnEnter();
            //Debug.Log("Enter Idle");
            Owner.playerAnimator.Play(nameof(PlayerAnimationName.Steal));
            Owner.playerMovement.moveEnabled = false;
            float animationLength = Owner.playerAnimator.GetCurrentClip().clip.length;
            timer = new Timer(animationLength);
            timer.Start();
            timer.OnTimerComplete += () =>
            {
                Machine.ChangeState<PlayerIdle>();
            };
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            timer.Tick(Time.deltaTime);
        }

        public override void OnExit()
        {
            base.OnExit();
            Owner.playerMovement.moveEnabled = true;
            timer.Stop();
        }
    }
}