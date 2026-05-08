using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity
{
    public interface IVkBridge
    {
        bool IsInitialized { get; }
        VkLaunchContext LaunchContext { get; }
        IVkBridgeRaw Raw { get; }
        IVkUserService User { get; }
        IVkStorageService Storage { get; }
        IVkBotLaunchService BotLaunch { get; }

        UniTask InitializeAsync(CancellationToken cancellationToken = default);
    }
}

