using Renkoff.VKBridgeUnity;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public static class VkAppServicesFactory
    {
        public static VkAppServices Create(VkAppServicesOptions options = null)
        {
            return Create(VkBridge.Instance, options);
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
    }
}
