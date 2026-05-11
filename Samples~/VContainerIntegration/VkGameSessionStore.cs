using System;

namespace Renkoff.VKBridgeUnity.Samples.VContainerGameFlow
{
    public sealed class VkGameSessionStore : IVkGameSessionStore
    {
        public bool HasSession { get; private set; }
        public VkGameSession Current { get; private set; }

        public void Set(VkGameSession session)
        {
            Current = session ?? throw new ArgumentNullException(nameof(session));
            HasSession = true;
        }
    }
}
