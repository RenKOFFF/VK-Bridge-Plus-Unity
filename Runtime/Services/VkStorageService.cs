using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;
using Renkoff.VKBridgeUnity.Serialization;

namespace Renkoff.VKBridgeUnity.Services
{
    public sealed class VkStorageService : IVkStorageService
    {
        private readonly IVkBridgeRaw _raw;

        public VkStorageService(IVkBridgeRaw raw)
        {
            _raw = raw;
        }

        public async UniTask SetAsync(string key, string value, CancellationToken cancellationToken = default)
        {
            var request = new VkStorageSetRequest
            {
                key = key,
                value = value
            };

            await _raw.SendAsync(VkBridgeMethods.StorageSet, VkBridgeJson.ToJson(request), cancellationToken);
        }

        public async UniTask<string> GetAsync(string key, CancellationToken cancellationToken = default)
        {
            var request = new VkStorageGetRequest
            {
                keys = new[] { key }
            };

            var json = await _raw.SendAsync(VkBridgeMethods.StorageGet, VkBridgeJson.ToJson(request), cancellationToken);
            var response = VkBridgeJson.FromJson<VkStorageGetResponse>(json);
            if (response?.keys == null || response.keys.Length == 0)
                return string.Empty;

            return response.keys[0]?.value ?? string.Empty;
        }
    }
}

