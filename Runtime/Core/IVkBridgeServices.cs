using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity
{
    public interface IVkUserService
    {
        UniTask<VkUserInfo> GetProfileAsync(CancellationToken cancellationToken = default);
    }

    public interface IVkStorageService
    {
        UniTask SetAsync(string key, string value, CancellationToken cancellationToken = default);
        UniTask<string> GetAsync(string key, CancellationToken cancellationToken = default);
    }

    public interface IVkBotLaunchService
    {
        VkLaunchContext GetLaunchContext();
        UniTask<VkBotLaunchPayload> ResolveAsync(CancellationToken cancellationToken = default);
    }
}

