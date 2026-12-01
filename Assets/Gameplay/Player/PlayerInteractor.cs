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
        
        private List<Interactable> interactables = new();
        
        public Interactable target => interactables.FirstOrDefault();
        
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
            if (other.transform.parent.TryGetComponent<Interactable>(out var interactable) && !interactables.Contains(interactable))
            {
                interactables.Add(interactable);
                SortInteractables();
            }
        }

        private void TriggerExit(Collider other)
        {
            if (other.transform.parent.TryGetComponent<Interactable>(out var interactable) && interactables.Contains(interactable))
            {
                target.Selection(false);
                interactables.Remove(interactable);
                SortInteractables();
            }
        }

        private void SortInteractables()
        {
            if (interactables.Count == 0)
                return;
            
            interactables.Sort((a, b) => Vector3.Distance(point.position, a.transform.position).CompareTo(Vector3.Distance(point.position, b.transform.position)));

            foreach (var interactable in interactables)
            {
                interactable.Selection(false);
            }
            target.Selection(true);
        }
        
        public void Interact(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                if (interactables.Count == 0)
                    return;

                if (target == null)
                    return;
                
                target.Interact(PlayerController.Instance.pawn);
            }
        }
    }
}