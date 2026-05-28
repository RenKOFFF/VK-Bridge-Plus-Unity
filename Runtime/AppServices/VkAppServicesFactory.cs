using Renkoff.VKBridgeUnity;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public static class VkAppServicesFactory
    {
        public static VkAppServices Create(VkAppServicesOptions options = null)
        {
            options = options ?? new VkAppServicesOptions();
            return Create(VkBridgeFactory.Create(CreateBridgeConfig(options)), options);
        }

        public static VkAppServices Create(IVkBridge bridge, VkAppServicesOptions options = null)
        {
            options = options ?? new VkAppServicesOptions();

            var sessionStore = new VkAppSessionStore();
            var backendClient = new VkBackendClient(options);
            var startupService = new VkAppStartupService(
                bridge,
                new VkLaunchDataParser(),
                backendClient,
                sessionStore,
                options);

            var scoreService = new VkScoreService(
                startupService,
                backendClient,
                options);

            return new VkAppServices(
                startupService,
                scoreService,
                sessionStore);
        }

        private static VkBridgeConfig CreateBridgeConfig(VkAppServicesOptions options)
        {
            return new VkBridgeConfig
            {
                BotPayloadResolveUrl = options.botPayloadResolveUrl,
                UseMockInEditor = true,
                MockUserInfo = options.mockUserInfo ?? new VkBridgeMockUserInfo()
            };
        }
    }
}
