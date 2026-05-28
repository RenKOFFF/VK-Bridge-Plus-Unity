using Renkoff.VKBridgeUnity.Transport;

namespace Renkoff.VKBridgeUnity
{
    public static class VkBridgeFactory
    {
        public static IVkBridge Create(VkBridgeConfig config = null)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return new VkBridgeClient(new WebGLVkBridgeTransport(), config);
#else
            return new VkBridgeClient(new MockVkBridgeTransport(config), config);
#endif
        }
    }
}

