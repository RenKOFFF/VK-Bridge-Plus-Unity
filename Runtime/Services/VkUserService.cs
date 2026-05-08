using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;
using Renkoff.VKBridgeUnity.Serialization;

namespace Renkoff.VKBridgeUnity.Services
{
    public sealed class VkUserService : IVkUserService
    {
        private readonly IVkBridgeRaw _raw;

        public VkUserService(IVkBridgeRaw raw)
        {
            _raw = raw;
        }

        public async UniTask<VkUserInfo> GetProfileAsync(CancellationToken cancellationToken = default)
        {
            var json = await _raw.SendAsync(VkBridgeMethods.GetUserInfo, "{}", cancellationToken);
            return VkBridgeJson.FromJson<VkUserInfo>(json);
        }
    }
}

