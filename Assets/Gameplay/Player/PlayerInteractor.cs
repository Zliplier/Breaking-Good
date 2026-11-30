using System;
using System.Collections.Generic;
using System.Linq;
using Gameplay.Interaction;
using InputSO;
using UnityEngine;
using UnityEngine.InputSystem;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Player
{
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Transform point;
        [field: SerializeField] public ColliderEventCaller colliderEventCaller { get; private set; }
        
        [Header("Input")]
        [field: SerializeField] public PlayerMapContext playerInputMap { get; private set; }
        
        private List<IInteractable> interactables = new();
        

        private void Awake()
        {
            colliderEventCaller.OnTriggerEnterEvent.AddListener(TriggerEnter);
            colliderEventCaller.OnTriggerExitEvent.AddListener(TriggerExit);
        }

        private void OnEnable()
        {
            playerInputMap.OnInteract += Interact;
        }

        private void OnDisable()
        {
            playerInputMap.OnInteract -= Interact;
        }

        private void TriggerEnter(Collider other)
        {
            if (other.TryGetComponent<IInteractable>(out var interactable) && !interactables.Contains(interactable))
            {
                interactables.Add(interactable);
            }
        }

        private void TriggerExit(Collider other)
        {
            if (other.TryGetComponent<IInteractable>(out var interactable) && interactables.Contains(interactable))
            {
                interactables.Remove(interactable);
            }
        }
        
        public void Interact(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (interactables.Count == 0)
                    return;
                
                IInteractable target = interactables.FirstOrDefault();

                if (target == null)
                    return;
                
                foreach (var interactable in interactables)
                {
                    if (Vector3.Distance(point.position, interactable.transform.position) < Vector3.Distance(point.position, target.transform.position))
                        target = interactable;
                }
                
                target.Interact();
            }
        }
    }
}