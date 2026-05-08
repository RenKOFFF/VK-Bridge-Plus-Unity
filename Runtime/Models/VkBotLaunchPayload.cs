using System;

namespace Renkoff.VKBridgeUnity.Models
{
    [Serializable]
    public sealed class VkBotLaunchPayload
    {
        public string hash;
        public string rawLaunchParams;
        public string resolvedPayloadJson;
    }
}

