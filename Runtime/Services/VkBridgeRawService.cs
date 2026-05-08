using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Transport;

namespace Renkoff.VKBridgeUnity.Services
{
    public sealed class VkBridgeRawService : IVkBridgeRaw
    {
        private readonly IVkBridgeTransport _transport;

        public VkBridgeRawService(IVkBridgeTransport transport)
        {
            _transport = transport;
        }

        public UniTask<string> SendAsync(string method, string parametersJson = "{}", CancellationToken cancellationToken = default)
        {
            return _transport.SendAsync(method, parametersJson, cancellationToken);
        }
    }
}

