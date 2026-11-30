namespace Zlipacket.Core.System.SaveLoad
{
    public interface ISaveLoad
    {
        public string SaveToJson(bool prettyPrint = true);
        public void LoadFromJson(string json);

        public void SaveToFile(string relativePath);
        public bool LoadFromFile(string relativePath);
    }
}