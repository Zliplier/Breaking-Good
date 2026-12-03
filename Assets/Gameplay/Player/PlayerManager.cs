using System;
using UnityEngine;
using Zlipacket.Core.Camera;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay.Player
{
    public class PlayerManager : PersistantSingleton<PlayerManager>
    {
        public Transform spawnTransform;
        [field: SerializeField] public GameObject playerPrefab { get; private set; }
        [field: SerializeField] public GameObject playerInstance { get; private set; }

        public GameObject SpawnPlayer(Vector3 spawnPosition)
        {
            if (playerInstance != null)
                return playerInstance;
            
            playerInstance = Instantiate(playerPrefab, spawnTransform == null ? transform : spawnTransform);
            playerInstance.transform.position = spawnPosition;
            playerInstance.name = "Player Instance";
            
            return playerInstance;
        }

        public void DestroyPlayer()
        {
            Destroy(playerInstance);
        }
    }
}