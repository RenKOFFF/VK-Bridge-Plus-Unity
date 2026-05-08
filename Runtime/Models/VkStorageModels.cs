using System;

namespace Renkoff.VKBridgeUnity.Models
{
    [Serializable]
    public sealed class VkStorageSetRequest
    {
        public string key;
        public string value;
    }

    [Serializable]
    public sealed class VkStorageGetRequest
    {
        public string[] keys;
    }

    [Serializable]
    public sealed class VkStorageGetResponse
    {
        public VkStorageEntry[] keys;
    }

    [Serializable]
    public sealed class VkStorageEntry
    {
        public string key;
        public string value;
    }
}

