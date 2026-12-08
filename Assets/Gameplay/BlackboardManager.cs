using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Zlipacket.Core.Blackboard;
using Zlipacket.Core.System.IO;
using Zlipacket.Core.Tools.Utilities;
namespace Gameplay
{
    public class BlackboardManager : Singleton<BlackboardManager>
    {
        public const string BLACKBOARD_RESOURCE_PATH = "Blackboard";
        public const string PLAYER_SAVE_BOARD = "Player_Save";
        
        public Dictionary<string, Blackboard> AllBlackboards { get; private set; } = new();

        public override void Awake()
        {
            base.Awake();
            Debug.Log("Initializing PlayerBlackboard");
            InitializeBlackboard();
        }
        
        public Blackboard GetBlackboard(string name) => AllBlackboards[name];

        public List<BlackboardData> LoadDefautlData()
            => Resources.LoadAll<BlackboardData>(BLACKBOARD_RESOURCE_PATH).ToList();
        
        private void InitializeBlackboard()
        {
            string savePath = FilePath.GetPathToPersistantData("Saves");
            if (!Directory.Exists(savePath)) {
                Directory.CreateDirectory(savePath);
            }

            foreach (var defaultData in LoadDefautlData())
            {
                Blackboard newBlackboard = new Blackboard();
                LoadBlackboard(defaultData.name, newBlackboard, defaultData);
                AllBlackboards.TryAdd(defaultData.name, newBlackboard);
            }
            
            SaveBlackboard();
        }

        private void LoadBlackboard(string blackboardName, Blackboard blackboard, BlackboardData blackboardDataDefault)
        {
            if (!blackboard.LoadFromFile(Path.Combine("Saves", blackboardName.ToString())))
            {
                if (blackboardDataDefault != null)
                    blackboardDataDefault.SetValuesOnBlackboard(blackboard);
                else
                    Debug.LogWarning($"Blackboard Default of {blackboardName.ToString()} not assigned.");
            }
        }

        public void SaveBlackboard()
        {
            foreach (var blackboardName in AllBlackboards.Keys)
            {
                AllBlackboards[blackboardName].SaveToFile(Path.Combine("Saves", blackboardName));
            }
        }
        
        private void OnApplicationQuit()
        {
            SaveBlackboard();
        }

        public void ResetAllBlackboard()
        {
            ZlipUtilities.DeleteRuntimeFolder(FilePath.GetPathToPersistantData("Saves"));

            // InitializeBlackboard() uses TryAdd, so without clearing the old in-memory values would stay and be saved again.
            AllBlackboards.Clear();
            InitializeBlackboard();
        }
        
        public T GetBlackboardKey<T>(string blackboardName, string key)
        {
            Blackboard blackboard = GetBlackboard(blackboardName);
            BlackboardKey blackboardKey = blackboard.GetOrRegisterKey(key);

            if (blackboard.TryGetValue(blackboardKey, out T value))
            {
                return value;
            }
            else
            {
                Debug.LogError($"The Key '{key}' does not exist in '{blackboardName}'.");
                return default(T);
            }
        }
        public void SetBlackboardValue<T>(string blackboardName, string key, T value)
        {
            Blackboard blackboard = GetBlackboard(blackboardName);
            if (blackboard == null)
            {
                Debug.LogError($"Blackboard: '{blackboardName}' not found.");
                return;
            }
            
            blackboard.SetValue(new BlackboardKey(key), value);
            SaveBlackboard();
        }
    }
}