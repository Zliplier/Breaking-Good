using System;
using UnityEngine;
using Zlipacket.Core.Tools.Extension;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Interaction
{
    public class Warp : Interactable
    {
        public Warp connectedWarp;
        public Transform warpPoint;
        public float cooldown = 0.5f;
        public bool showConnectedWarpInteract = false;

        private float lockedUntil;

        public bool IsOnCooldown => Time.time < lockedUntil;

        public void StartCooldown() => lockedUntil = Time.time + cooldown;

        public override void Interact(GameObject interactor)
        {
            if (connectedWarp == null || IsOnCooldown)
                return;
            
            onInteract?.Invoke();

            // Lock both so you can't instantly ping-pong or double-trigger
            StartCooldown();
            connectedWarp.StartCooldown();

            Teleport(interactor, connectedWarp.warpPoint.position);
        }

        private static void Teleport(GameObject obj, Vector3 position)
        {
            /*if (obj.TryGetComponent<CharacterController>(out var cc))
            {
                cc.enabled = false;               // CC overrides transform changes otherwise
                obj.transform.position = position;
                cc.enabled = true;
            }
            else */
            if (obj.TryGetComponentInChildren<Rigidbody>(out var rb))
            {
                rb.position = position;
                rb.transform.position = position;
                // Optionally zero the velocity here
                // (rb.velocity in older Unity, rb.linearVelocity in Unity 6)
            }
            else
            {
                obj.transform.position = position;
            }

            Physics.SyncTransforms(); // make triggers/colliders see the new position right away
        }

        public override void Selection(bool isSelected)
        {
            base.Selection(isSelected);

            if (connectedWarp != null && connectedWarp.outline.outlineEnabled != isSelected && showConnectedWarpInteract)
                connectedWarp.Selection(isSelected);
        }
    }
}