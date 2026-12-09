using Zlipacket.Core.HSM;

namespace Gameplay.Player.PlayerState
{
    public class PlayerFail : State<PlayerController>
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            Owner.playerAnimator.Play(nameof(PlayerAnimationName.Fail));
            Owner.playerMovement.moveEnabled = false;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}