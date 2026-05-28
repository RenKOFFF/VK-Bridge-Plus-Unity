using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;
using Renkoff.VKBridgeUnity.Serialization;

namespace Renkoff.VKBridgeUnity.Transport
{
    public sealed class MockVkBridgeTransport : IVkBridgeTransport
    {
        private readonly VkBridgeConfig _config;
        private readonly Dictionary<string, string> _storage = new Dictionary<string, string>();

        public MockVkBridgeTransport(VkBridgeConfig config = null)
        {
            _config = config ?? new VkBridgeConfig();
        }

        public UniTask<string> SendAsync(string method, string parametersJson, CancellationToken cancellationToken = default)
        {
            switch (method)
            {
                case VkBridgeMethods.Init:
                    return UniTask.FromResult("{\"result\":true}");

                case VkBridgeMethods.GetUserInfo:
                    return UniTask.FromResult((_config.MockUserInfo ?? new VkBridgeMockUserInfo()).ToJson());

                case VkBridgeMethods.StorageSet:
                    return UniTask.FromResult(SetStorage(parametersJson));

                case VkBridgeMethods.StorageGet:
                    return UniTask.FromResult(GetStorage(parametersJson));

                default:
                    return UniTask.FromResult("{}");
            }
        }

        private string SetStorage(string parametersJson)
        {
            var request = VkBridgeJson.FromJson<VkStorageSetRequest>(parametersJson);
            if (request != null && !string.IsNullOrEmpty(request.key))
                _storage[request.key] = request.value ?? string.Empty;

            return "{\"result\":true}";
        }

        private string GetStorage(string parametersJson)
        {
            var request = VkBridgeJson.FromJson<VkStorageGetRequest>(parametersJson);
            var key = request?.keys != null && request.keys.Length > 0 ? request.keys[0] : string.Empty;
            _storage.TryGetValue(key, out var value);

            var response = new VkStorageGetResponse
            {
                keys = new[]
                {
                    new VkStorageEntry
                    {
                        key = key,
                        value = value ?? string.Empty
                    }
                }
            };

            return VkBridgeJson.ToJson(response);
        }
    }
}

