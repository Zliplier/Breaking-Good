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
            
            playerInstance = Instantiate(playerPrefab, spawnPosition, Quaternion.identity);
            playerInstance.transform.parent = spawnTransform;
            playerInstance.name = "Player Instance";
            
            return playerInstance;
        }

        public void RemovePlayer()
        {
            Destroy(playerInstance);
        }
    }
}