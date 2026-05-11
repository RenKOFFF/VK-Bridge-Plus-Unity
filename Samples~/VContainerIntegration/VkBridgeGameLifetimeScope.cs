using Renkoff.VKBridgeUnity.Transport;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Renkoff.VKBridgeUnity.Samples.VContainerGameFlow
{
    public sealed class VkBridgeGameLifetimeScope : LifetimeScope
    {
        [SerializeField] private VkGameFlowSettings settings = new VkGameFlowSettings();

        protected override void Configure(IContainerBuilder builder)
        {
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
            builder.RegisterComponentInHierarchy<VkGameBootstrapper>();
        }
    }
}
