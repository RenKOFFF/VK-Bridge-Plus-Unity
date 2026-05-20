using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public interface IVkGameStartupService
    {
        UniTask<VkGameSession> InitializeAsync(CancellationToken cancellationToken = default);
    }

    public interface IVkScoreService
    {
        UniTask SubmitScoreAsync(string gameId, int score, CancellationToken cancellationToken = default);
    }

    public interface IVkGameSessionStore
    {
        bool HasSession { get; }
        VkGameSession Current { get; }
        void Set(VkGameSession session);
    }

    public interface IVkBotLaunchDataParser
    {
        VkParsedBotLaunchData Parse(VkBotLaunchPayload payload, VkGameFlowSettings settings);
    }

    public interface IVkGameBackendClient
    {
        UniTask RegisterAsync(VkGameRegistrationRequest payload, CancellationToken cancellationToken = default);
        UniTask SubmitScoreAsync(VkGameScoreSubmitRequest payload, CancellationToken cancellationToken = default);
    }
}
