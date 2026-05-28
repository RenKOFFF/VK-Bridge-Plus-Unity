using System;
using Renkoff.VKBridgeUnity.Models;
using Renkoff.VKBridgeUnity.Serialization;

namespace Renkoff.VKBridgeUnity
{
    [Serializable]
    public sealed class VkBridgeMockUserInfo
    {
        public int id = 1;
        public string first_name = "VK";
        public string last_name = "Tester";
        public string photo_100 = string.Empty;
        public string photo_200 = string.Empty;

        public string ToJson()
        {
            return VkBridgeJson.ToJson(
                new VkUserInfo
                {
                    id = id,
                    first_name = first_name ?? string.Empty,
                    last_name = last_name ?? string.Empty,
                    photo_100 = photo_100 ?? string.Empty,
                    photo_200 = photo_200 ?? string.Empty
                });
        }
    }
}
