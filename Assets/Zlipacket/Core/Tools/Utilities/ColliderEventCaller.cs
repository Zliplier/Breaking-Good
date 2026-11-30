using System;
using UnityEngine;
using UnityEngine.Events;

namespace Zlipacket.Core.Tools.Utilities
{
    [RequireComponent(typeof(Collider))]
    public class ColliderEventCaller : MonoBehaviour
    {
        [Header("Collision Events")]
        [Space]
        public UnityEvent<Collision> OnCollisionEnterEvent;
        public UnityEvent<Collision> OnCollisionStayEvent;
        public UnityEvent<Collision> OnCollisionExitEvent;
        [Header("Trigger Events")]
        [Space]
        public UnityEvent<Collider> OnTriggerEnterEvent;
        public UnityEvent<Collider> OnTriggerStayEvent;
        public UnityEvent<Collider> OnTriggerExitEvent;
        
        private void OnCollisionEnter(Collision other)
        {
            OnCollisionEnterEvent?.Invoke(other);
        }

        private void OnCollisionStay(Collision other)
        {
            OnCollisionStayEvent?.Invoke(other);
        }

        private void OnCollisionExit(Collision other)
        {
            OnCollisionExitEvent?.Invoke(other);
        }

        private void OnTriggerEnter(Collider other)
        {
            OnTriggerEnterEvent?.Invoke(other);
        }

        private void OnTriggerStay(Collider other)
        {
            OnTriggerStayEvent?.Invoke(other);
        }

        private void OnTriggerExit(Collider other)
        {
            OnTriggerExitEvent?.Invoke(other);
        }
    }
}