using UnityEngine;
using Zlipacket.Core.HSM;

namespace Gameplay.Player.PlayerState
{
    public class PlayerHide : State<PlayerController>
    {
        public override void OnEnter()
        {
            base.OnEnter();
            
            Owner.playerStealth.Hide();
            Owner.playerMovement.moveEnabled = false;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            
        }

        public override void OnExit()
        {
            base.OnExit();
            
            Owner.playerStealth.Show();
            Owner.playerMovement.moveEnabled = true;
        }
    }
}