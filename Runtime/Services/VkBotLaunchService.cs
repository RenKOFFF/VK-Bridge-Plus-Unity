using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity.Services
{
    public sealed class VkBotLaunchService : IVkBotLaunchService
    {
        private readonly VkLaunchContext _launchContext;

        public VkBotLaunchService(VkLaunchContext launchContext, VkBridgeConfig config)
        {
            _launchContext = launchContext;
        }

        public VkLaunchContext GetLaunchContext()
        {
            return _launchContext;
        }

        public UniTask<VkBotLaunchPayload> ResolveAsync(CancellationToken cancellationToken = default)
        {
            // The secure implementation belongs on a backend. For now we expose
            // the launch data so the game can pass it to its own server.
            var payload = new VkBotLaunchPayload
            {
                hash = _launchContext.hash,
                rawLaunchParams = _launchContext.rawLaunchParams,
                resolvedPayloadJson = string.Empty
            };

            return UniTask.FromResult(payload);
        }
    }
}

