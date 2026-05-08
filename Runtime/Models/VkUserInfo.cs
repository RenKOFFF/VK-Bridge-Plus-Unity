using System;

namespace Renkoff.VKBridgeUnity.Models
{
    [Serializable]
    public sealed class VkUserInfo
    {
        public int id;
        public string first_name;
        public string last_name;
        public string photo_100;
        public string photo_200;
        public string city;
        public string country;
        public string timezone;
    }
}

