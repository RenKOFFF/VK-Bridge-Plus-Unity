using System.Threading;
using Cysharp.Threading.Tasks;

namespace Renkoff.VKBridgeUnity
{
    public interface IVkBridgeRaw
    {
        UniTask<string> SendAsync(string method, string parametersJson = "{}", CancellationToken cancellationToken = default);
    }
}

