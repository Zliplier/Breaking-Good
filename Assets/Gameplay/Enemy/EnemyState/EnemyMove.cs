using UnityEngine;
using Zlipacket.Core.HSM;

namespace Gameplay.Enemy.EnemyState
{
    public class EnemyMove : State<EnemyController>
    {
        public override void OnEnter()
        {
            base.OnEnter();
            Owner.enemyAnimator.Play(nameof(EnemyAnimationName.Move));
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            
            Owner.enemyAnimator.Flip(Owner.enemyMovement.IsFacingRight);

            if (Owner.enemyMovement.movementInput.Equals(Vector3.zero))
            {
                Machine.ChangeState<EnemyIdle>();
            }
        }
    }
}