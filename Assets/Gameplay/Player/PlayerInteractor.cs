using System.Collections.Generic;
using Gameplay.Interaction;
using Gameplay.Scene;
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

        private readonly List<Interactable> interactables = new();
        private Interactable current;

        public Interactable target => current;

        private void Awake()
        {
            colliderEventCaller.OnTriggerEnterEvent.AddListener(TriggerEnter);
            colliderEventCaller.OnTriggerExitEvent.AddListener(TriggerExit);
        }

        private void OnDestroy()
        {
            colliderEventCaller.OnTriggerEnterEvent.RemoveListener(TriggerEnter);
            colliderEventCaller.OnTriggerExitEvent.RemoveListener(TriggerExit);
        }

        private void OnEnable()  => playerInputMap.OnInteract += Interact;
        private void OnDisable() => playerInputMap.OnInteract -= Interact;

        private void Update() => RefreshTarget();

        private void TriggerEnter(Collider other)
        {
            var interactable = other.GetComponentInParent<Interactable>();
            if (interactable != null && !interactables.Contains(interactable))
                interactables.Add(interactable);
        }

        private void TriggerExit(Collider other)
        {
            var interactable = other.GetComponentInParent<Interactable>();
            if (interactable != null)
                interactables.Remove(interactable);
        }

        private void RefreshTarget()
        {
            interactables.RemoveAll(i => i == null || !i.isActiveAndEnabled);

            Interactable best = null;
            float bestDist = float.MaxValue;

            foreach (var i in interactables)
            {
                float d = (point.position - i.transform.position).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = i;
                }
            }

            if (best == current)
                return;

            if (current != null)
                current.Selection(false);

            current = best;

            if (current != null)
                current.Selection(true);
        }

        public void Interact(InputAction.CallbackContext context)
        {
            if (!context.performed || current == null || PauseManager.Instance.IsPaused || HeistScene.Instance.IsPlayerWin || HeistScene.Instance.IsGameOver)
                return;

            current.Interact(PlayerController.Instance.pawn);
        }
    }
}