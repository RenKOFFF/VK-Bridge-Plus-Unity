using System;
using Renkoff.VKBridgeUnity.Transport;
using VContainer;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public static class VkGameVContainerExtensions
    {
        public static void RegisterVkGameServices(
            this IContainerBuilder builder,
            VkGameFlowSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            builder.RegisterInstance(settings);
            builder.RegisterInstance(
                new VkBridgeConfig
                {
                    BotPayloadResolveUrl = settings.botPayloadResolveUrl,
                    UseMockInEditor = true
                });

#if UNITY_WEBGL && !UNITY_EDITOR
            builder.Register<WebGLVkBridgeTransport>(Lifetime.Singleton).As<IVkBridgeTransport>();
#else
            builder.Register<MockVkBridgeTransport>(Lifetime.Singleton).As<IVkBridgeTransport>();
#endif

            builder.Register<VkBridgeClient>(Lifetime.Singleton).As<IVkBridge>();
            builder.Register<VkBotLaunchDataParser>(Lifetime.Singleton).As<IVkBotLaunchDataParser>();
            builder.Register<VkGameSessionStore>(Lifetime.Singleton).As<IVkGameSessionStore>();
            builder.Register<VkGameBackendClient>(Lifetime.Singleton).As<IVkGameBackendClient>();
            builder.Register<VkGameStartupService>(Lifetime.Singleton).As<IVkGameStartupService>();
            builder.Register<VkScoreService>(Lifetime.Singleton).As<IVkScoreService>();
        }
    }
}
