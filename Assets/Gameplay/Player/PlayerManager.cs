using System;
using UnityEngine;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Player
{
    public class PlayerManager : PersistantSingleton<PlayerManager>
    {
        public Transform spawnTransform;
        [field: SerializeField] public GameObject playerPrefab { get; private set; }
        [field: SerializeField] public GameObject playerInstance { get; private set; }

        public GameObject SpawnPlayer()
        {
            if (playerInstance != null)
                return playerInstance;
            
            playerInstance = Instantiate(playerPrefab, spawnTransform == null ? transform : spawnTransform);
            
            return playerInstance;
        }

        public void DestroyPlayer()
        {
            Destroy(playerInstance);
        }
    }
}