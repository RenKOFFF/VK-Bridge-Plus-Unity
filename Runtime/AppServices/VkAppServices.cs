namespace Renkoff.VKBridgeUnity.AppServices
{
    public sealed class VkAppServices
    {
        public VkAppServices(
            IVkAppStartupService startup,
            IVkScoreService score,
            IVkAppSessionStore sessionStore)
        {
            Startup = startup;
            Score = score;
            SessionStore = sessionStore;
        }

        public IVkAppStartupService Startup { get; }
        public IVkScoreService Score { get; }
        public IVkAppSessionStore SessionStore { get; }
    }
}
