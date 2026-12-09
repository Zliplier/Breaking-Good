using System;
using System.Collections;
using Gameplay.Player;
using Gameplay.Scene;
using UnityEngine;
using Zlipacket.Core.Misc;

namespace Gameplay.Enemy
{
    public class EnemyVision : MonoBehaviour
    {
        public FieldOfView2D fieldOfView;

        public float damagePerSecond = 30f;

        private Coroutine spotCoroutine = null;
        public bool IsSpotted => spotCoroutine != null;
        
        private void Start()
        {
            fieldOfView.OnTargetEnter.AddListener(OnTargetEnter);
            fieldOfView.OnTargetExit.AddListener(OnTargetExit);
        }

        private void OnTargetEnter(Transform target)
        {
            Debug.Log("Player enter");
            
            if (spotCoroutine != null)
                StopCoroutine(spotCoroutine);

            spotCoroutine = StartCoroutine(Spotting());
        }

        private void OnTargetExit(Transform target)
        {
            Debug.Log("Player exit");
            
            if (spotCoroutine != null)
                StopCoroutine(spotCoroutine);
            
            spotCoroutine = null;
        }

        private IEnumerator Spotting()
        {
            while (fieldOfView.CanSeeTarget)
            {
                if (!PlayerController.Instance.playerStealth.IsHiding)
                {
                    //Debug.Log("Player Spotted");
                    HeistScene.Instance.DamageTick(damagePerSecond * Time.fixedDeltaTime);
                }
                
                yield return new WaitForFixedUpdate();
            }

            spotCoroutine = null;
        }
    }
}