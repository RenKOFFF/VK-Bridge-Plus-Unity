using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public interface IVkAppStartupService
    {
        UniTask<VkAppSession> InitializeAsync(CancellationToken cancellationToken = default);
    }

    public interface IVkScoreService
    {
        UniTask SubmitScoreAsync(string gameId, int score, CancellationToken cancellationToken = default);
    }

    public interface IVkAppSessionStore
    {
        bool HasSession { get; }
        VkAppSession Current { get; }
        void Set(VkAppSession session);
    }

    public interface IVkLaunchDataParser
    {
        VkParsedLaunchData Parse(VkBotLaunchPayload payload, VkAppServicesOptions options);
    }

    public interface IVkBackendClient
    {
        UniTask RegisterAsync(VkAppRegistrationRequest payload, CancellationToken cancellationToken = default);
        UniTask SubmitScoreAsync(VkAppScoreSubmitRequest payload, CancellationToken cancellationToken = default);
    }
}
