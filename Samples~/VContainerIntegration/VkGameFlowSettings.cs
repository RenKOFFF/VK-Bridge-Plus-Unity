using UnityEngine;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    [CreateAssetMenu(
        fileName = "VkGameFlowSettings",
        menuName = "VK Bridge/Game Flow Settings")]
    public sealed class VkGameFlowSettings : ScriptableObject
    {
        public string fallbackGameId = "test_game";
        public string fallbackGameType = "default";
        public string manualChatBotId;
        public bool preferBotLaunchId = true;
        public string botPayloadResolveUrl;
        public string registrationEndpointUrl;
        public string recordEndpointUrl;
        public bool keepBestScore = true;
    }
}
