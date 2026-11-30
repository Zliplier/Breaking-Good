using UnityEngine;
using Zlipacket.Core.HSM;

namespace Gameplay.Player.PlayerState
{
    public class PlayerHide : State<PlayerController>
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            //Owner.playerAnimator.Play(nameof(PlayerAnimationName.Hide));
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
        }
    }
}