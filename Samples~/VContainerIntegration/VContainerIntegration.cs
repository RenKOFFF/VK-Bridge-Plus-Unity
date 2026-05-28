using System;
using Renkoff.VKBridgeUnity;
using Renkoff.VKBridgeUnity.AppServices;
using Renkoff.VKBridgeUnity.Transport;
using VContainer;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public static class VContainerIntegration
    {
        public static void RegisterVkServices(
            this IContainerBuilder builder,
            VkAppServicesSettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException(nameof(settings));

            builder.RegisterVkServices(settings.Options);
        }

        public static void RegisterVkServices(
            this IContainerBuilder builder,
            VkAppServicesOptions options)
        {
            if (options == null)
                throw new ArgumentNullException(nameof(options));

            builder.RegisterInstance(options);
            builder.RegisterInstance(
                new VkBridgeConfig
                {
                    BotPayloadResolveUrl = options.botPayloadResolveUrl,
                    UseMockInEditor = true,
                    MockUserInfo = options.mockUserInfo ?? new VkBridgeMockUserInfo()
                });

#if UNITY_WEBGL && !UNITY_EDITOR
            builder.Register<WebGLVkBridgeTransport>(Lifetime.Singleton).As<IVkBridgeTransport>();
#else
            builder.Register<MockVkBridgeTransport>(Lifetime.Singleton).As<IVkBridgeTransport>();
#endif

            builder.Register<VkBridgeClient>(Lifetime.Singleton).As<IVkBridge>();
            builder.Register<VkLaunchDataParser>(Lifetime.Singleton).As<IVkLaunchDataParser>();
            builder.Register<VkAppSessionStore>(Lifetime.Singleton).As<IVkAppSessionStore>();
            builder.Register<VkBackendClient>(Lifetime.Singleton).As<IVkBackendClient>();
            builder.Register<VkAppStartupService>(Lifetime.Singleton).As<IVkAppStartupService>();
            builder.Register<VkScoreService>(Lifetime.Singleton).As<IVkScoreService>();
            builder.Register<VkAppServices>(Lifetime.Singleton);
        }

        public static void RegisterVkGameServices(
            this IContainerBuilder builder,
            VkAppServicesSettings settings)
        {
            builder.RegisterVkServices(settings);
        }

        public static void RegisterVkGameServices(
            this IContainerBuilder builder,
            VkAppServicesOptions options)
        {
            builder.RegisterVkServices(options);
        }
    }
}
