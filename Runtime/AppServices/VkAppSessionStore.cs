using System;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public sealed class VkAppSessionStore : IVkAppSessionStore
    {
        public bool HasSession { get; private set; }
        public VkAppSession Current { get; private set; }

        public void Set(VkAppSession session)
        {
            Current = session ?? throw new ArgumentNullException(nameof(session));
            HasSession = true;
        }
    }
}
