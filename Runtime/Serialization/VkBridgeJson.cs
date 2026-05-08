using UnityEngine;

namespace Renkoff.VKBridgeUnity.Serialization
{
    public static class VkBridgeJson
    {
        public static string ToJson<T>(T value)
        {
            return JsonUtility.ToJson(value);
        }

        public static T FromJson<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default;

            return JsonUtility.FromJson<T>(json);
        }
    }
}

