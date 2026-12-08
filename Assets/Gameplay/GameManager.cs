using Zlipacket.Core.Scene;
using Zlipacket.Core.Tools.Utilities;

namespace Gameplay
{
    public class GameManager : PersistantSingleton<GameManager>
    {
        public const string SAVE_FORMAT = "Player_Save";
        public const string LEVEL_FORMAT = "Level_";

        public int maxLevel;
        public int currentLevel = 0;

        public int CurrentLevelScore
        {
            get => GetScore(currentLevel);
            set
            {
                if (value > CurrentLevelScore)
                    SetScore(currentLevel, value);
            }
        }

        public int GetScore(int level)
            => BlackboardManager.Instance.GetBlackboardKey<int>(SAVE_FORMAT, LEVEL_FORMAT + level);
        
        public void SetScore(int level, int score)
            => BlackboardManager.Instance.SetBlackboardValue(SAVE_FORMAT, LEVEL_FORMAT + level, score);
        
        public void NextLevel()
        {
            if (currentLevel + 1 > maxLevel)
                return;
            
            currentLevel++;
            SceneManager.Instance.LoadScene(LEVEL_FORMAT + currentLevel);
        }
    }
}