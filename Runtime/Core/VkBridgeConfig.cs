namespace Renkoff.VKBridgeUnity
{
    public sealed class VkBridgeConfig
    {
        public string BotPayloadResolveUrl { get; set; }
        public bool UseMockInEditor { get; set; } = true;
        public VkBridgeMockUserInfo MockUserInfo { get; set; } = new VkBridgeMockUserInfo();
    }
}
