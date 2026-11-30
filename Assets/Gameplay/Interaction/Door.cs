using UnityEngine;

namespace Gameplay.Interaction
{
    public class Door : Interactable
    {
        public Door connectedDoor;
        
        public Transform doorPoint;
        
        public override void Interact(GameObject interactor)
        {
            interactor.transform.position = connectedDoor.doorPoint.position;
        }

        public override void Selection(bool isSelected)
        {
            base.Selection(isSelected);
            
            connectedDoor?.Selection(isSelected);
        }
    }
}