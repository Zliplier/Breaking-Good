using System.Collections.Generic;

namespace Zlipacket.Core.Tools.Extension
{
    public static class DictionaryExtension
    {
        // A reusable TryGet pattern for finding a key by its value
        public static bool TryGetKey<K, V>(this Dictionary<K, V> dictionary, V targetValue, out K key)
        {
            foreach (KeyValuePair<K, V> pair in dictionary)
            {
                if (EqualityComparer<V>.Default.Equals(pair.Value, targetValue))
                {
                    key = pair.Key;
                    return true;
                }
            }
            key = default;
            return false;
        }
    }
}