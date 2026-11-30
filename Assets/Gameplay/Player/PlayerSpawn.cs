using System;
using UnityEngine;

namespace Gameplay.Player
{
    public class PlayerSpawn : MonoBehaviour
    {
        public bool spawnOnStart = true;
        
        public Transform spawnPosition;
        
        private void Start()
        {
            if (spawnOnStart)
                PlayerManager.Instance.SpawnPlayer(spawnPosition == null ? transform.position : spawnPosition.position);
        }
    }
}