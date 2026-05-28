namespace Renkoff.VKBridgeUnity.AppServices
{
    public sealed class VkAppServices
    {
        public VkAppServices(
            IVkAppStartupService startup,
            IVkAppSessionStore sessionStore)
        {
            Startup = startup;
            SessionStore = sessionStore;
        }

        public IVkAppStartupService Startup { get; }
        public IVkAppSessionStore SessionStore { get; }
    }
}
