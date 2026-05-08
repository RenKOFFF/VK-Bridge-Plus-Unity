using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity
{
    public static class VkBridge
    {
        private static IVkBridge _instance;

        public static bool IsInitialized => Instance.IsInitialized;
        public static VkLaunchContext LaunchContext => Instance.LaunchContext;
        public static IVkBridgeRaw Raw => Instance.Raw;
        public static IVkUserService User => Instance.User;
        public static IVkStorageService Storage => Instance.Storage;
        public static IVkBotLaunchService BotLaunch => Instance.BotLaunch;

        public static IVkBridge Instance
        {
            get
            {
                if (_instance == null)
                    _instance = VkBridgeFactory.Create();

                return _instance;
            }
        }

        public static void SetInstance(IVkBridge instance)
        {
            _instance = instance ?? throw new ArgumentNullException(nameof(instance));
        }

        public static UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            return Instance.InitializeAsync(cancellationToken);
        }
    }
}

