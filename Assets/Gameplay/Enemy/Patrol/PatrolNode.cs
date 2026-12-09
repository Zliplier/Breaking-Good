using System;
using System.Collections.Generic;
using UnityEngine;
using Zlipacket.Core.Tools.Attibute;

namespace Gameplay.Enemy.Patrol
{
    public class PatrolNode : MonoBehaviour
    {
        public List<PatrolOrder> patrolOrders;
    }

    [Serializable]
    public class PatrolOrder
    {
        public PatrolOrderType orderType;
        
        [ShowIf(nameof(orderType), PatrolOrderType.Wait)]
        public int waitTime;
        [ShowIf(nameof(orderType), PatrolOrderType.Flip)]
        public bool isRight;
        [ShowIf(nameof(orderType), PatrolOrderType.MoveTo)]
        public PatrolNode destination;
    }

    public enum PatrolOrderType
    {
        Wait, 
        Flip, 
        MoveTo, 
    }
}