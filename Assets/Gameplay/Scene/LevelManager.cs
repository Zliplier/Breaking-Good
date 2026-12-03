using System;
using Zlipacket.Core.Tools.Utilities;
using Zlipacket.Core.UI;

namespace Gameplay.Scene
{
    public class LevelManager : Singleton<LevelManager>
    {
        public SerializableDictionary<string, StarDisplay> levelsDisplay;

        public void Start()
        {
            SetStars();
        }

        public void SetStars()
        {
            foreach (var levelSave in BlackboardManager.Instance.GetBlackboard(BlackboardManager.PLAYER_SAVE_BOARD).Entries)
            {
                int saveValue = (int)levelSave.Value;
                
                if (saveValue <= 0)
                    continue;
                
                if (levelsDisplay.TryGetValue(levelSave.Key.ToString(), out StarDisplay levelDisplay))
                {
                    levelDisplay.Show(saveValue);
                }
            }
        }
    }
}