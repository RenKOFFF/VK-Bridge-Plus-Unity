using System.Threading;
using Cysharp.Threading.Tasks;

namespace Renkoff.VKBridgeUnity.Transport
{
    public interface IVkBridgeTransport
    {
        UniTask<string> SendAsync(string method, string parametersJson, CancellationToken cancellationToken = default);
    }
}

