using System;
using System.Collections;
using Gameplay.Enemy.EnemyState;
using Gameplay.Enemy.Patrol;
using UnityEngine;
using Zlipacket.Core.HSM;

namespace Gameplay.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        [field: SerializeField] public GameObject pawn { get; private set; }
        
        [field: SerializeField] public EnemyMovement enemyMovement { get; private set; }
        [field: SerializeField] public EnemyVision enemyVision { get; private set; }
        [field: SerializeField] public EnemyAnimator enemyAnimator { get; private set; }

        public PatrolNode startingNode;
        
        private StateMachine<EnemyController> stateMachine;
        
        private Coroutine patrolCoroutine = null;

        private void Awake()
        {
            stateMachine = new StateMachine<EnemyController>(this);

            stateMachine.AddState<EnemyIdle>();
            stateMachine.AddState<EnemyMove>();
        }
        
        private void Start()
        {
            stateMachine.Start<EnemyIdle>();
            ExecuteNode(startingNode);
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

        public void ExecuteNode(PatrolNode node)
        {
            if (patrolCoroutine != null)
                StopCoroutine(patrolCoroutine);

            patrolCoroutine = StartCoroutine(ExecutingNode(node));
        }

        public IEnumerator ExecutingNode(PatrolNode node)
        {
            foreach (var order in node.patrolOrders)
            {
                switch (order.orderType)
                {
                    case PatrolOrderType.Wait:
                        yield return new WaitForSeconds(order.waitTime);
                        break;
                    case PatrolOrderType.Flip:
                        Flip(order.isRight);
                        break;
                    case PatrolOrderType.MoveTo:
                        enemyMovement.SetDestination(order.destination);
                        break;
                }
                
                yield return null;
            }
            
            patrolCoroutine = null;
        }

        public void Flip(bool isRight)
        {
            enemyMovement.IsFacingRight = isRight;
            enemyAnimator.Flip(isRight);
        }
    }
}