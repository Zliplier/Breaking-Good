using System.IO;
using UnityEngine;

namespace Zlipacket.Core.System.IO
{
    public class FilePath
    {
        public static string GetPathToPersistantData(string dataName)
        {
            return Path.Combine(Application.persistentDataPath, dataName);
        }
    }
}