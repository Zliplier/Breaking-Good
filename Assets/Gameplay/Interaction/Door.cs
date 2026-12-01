using System;
using UnityEngine;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Interaction
{
    public class Door : Interactable
    {
        public Door connectedDoor;
        
        public Transform doorPoint;

        public float cooldown = 0.5f;
        
        private Timer timer;

        private void Awake()
        {
            timer = new Timer(cooldown);
            timer.Stop();
        }

        private void Update()
        {
            timer.Tick(Time.deltaTime);
        }

        public override void Interact(GameObject interactor)
        {
            if (timer.IsRunning)
                return;
            
            interactor.transform.position = connectedDoor.doorPoint.position;
            connectedDoor.timer.Start();
        }

        public override void Selection(bool isSelected)
        {
            base.Selection(isSelected);
            if (connectedDoor.outline.outlineEnabled != isSelected)
                connectedDoor?.Selection(isSelected);
        }
    }
}