using UnityEngine;
using Zlipacket.Core.HSM;

namespace Gameplay.Enemy.EnemyState
{
    public class EnemyIdle : State<EnemyController>
    {
        public override void OnEnter()
        {
            base.OnEnter();
            //Debug.Log("Enter Idle");
            Owner.enemyAnimator.Play(nameof(EnemyAnimationName.Idle));
        }

        public override void OnUpdate()
        {
            base.OnUpdate();

            if (!Owner.enemyMovement.movementInput.Equals(Vector3.zero))
            {
                Machine.ChangeState<EnemyMove>();
            }
        }
    }
}