using System;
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
        }
    }
}