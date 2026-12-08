using System;
using Gameplay.Enemy.EnemyState;
using UnityEngine;
using Zlipacket.Core.HSM;

namespace Gameplay.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        private StateMachine<EnemyController> stateMachine;

        private void Awake()
        {
            stateMachine = new StateMachine<EnemyController>(this);

            stateMachine.AddState<EnemyIdle>();
            stateMachine.AddState<EnemyPatrol>();
            stateMachine.AddState<EnemyInvestigate>();
        }
        
        private void Start()
        {
            stateMachine.Start<EnemyIdle>();
        }
    }
}