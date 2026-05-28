using System;

namespace Renkoff.VKBridgeUnity.AppServices
{
    [Serializable]
    public sealed class VkAppServicesOptions
    {
        public string fallbackGameId = "test_game";
        public string fallbackGameType = "default";
        public string manualChatBotId;
        public bool preferBotLaunchId = true;
        public string botPayloadResolveUrl;
        public string registrationEndpointUrl;
        public string recordEndpointUrl;
        public bool keepBestScore = true;
        public VkBridgeMockUserInfo mockUserInfo = new VkBridgeMockUserInfo();
    }
}
