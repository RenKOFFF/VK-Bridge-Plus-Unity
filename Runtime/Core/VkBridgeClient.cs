using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;
using Renkoff.VKBridgeUnity.Services;
using Renkoff.VKBridgeUnity.Transport;

namespace Renkoff.VKBridgeUnity
{
    public sealed class VkBridgeClient : IVkBridge
    {
        private readonly IVkBridgeTransport _transport;

        public bool IsInitialized { get; private set; }
        public VkLaunchContext LaunchContext { get; private set; }
        public IVkBridgeRaw Raw { get; }
        public IVkUserService User { get; }
        public IVkStorageService Storage { get; }
        public IVkBotLaunchService BotLaunch { get; }

        public VkBridgeClient(IVkBridgeTransport transport, VkBridgeConfig config = null)
        {
            _transport = transport;
            Raw = new VkBridgeRawService(_transport);
            User = new VkUserService(Raw);
            Storage = new VkStorageService(Raw);
            LaunchContext = VkLaunchContext.FromCurrentUrl();
            BotLaunch = new VkBotLaunchService(LaunchContext, config);
        }

        public async UniTask InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (IsInitialized)
                return;

            await Raw.SendAsync(VkBridgeMethods.Init, "{}", cancellationToken);
            LaunchContext = VkLaunchContext.FromCurrentUrl();
            IsInitialized = true;
        }
    }
}

