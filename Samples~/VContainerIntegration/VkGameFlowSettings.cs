using System;

namespace Renkoff.VKBridgeUnity.Samples.VContainerGameFlow
{
    [Serializable]
    public sealed class VkGameFlowSettings
    {
        public bool runOnStart = true;
        public bool sendTestRecordOnStart;
        public string fallbackGameId = "test_game";
        public string fallbackGameType = "default";
        public string manualChatBotId;
        public bool preferBotLaunchId = true;
        public string botPayloadResolveUrl;
        public string registrationEndpointUrl;
        public string recordEndpointUrl;
        public bool keepBestScore = true;
        public int testScore = 100;
    }
}
