using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public sealed class VkScoreService : IVkScoreService
    {
        private readonly List<VkGameScoreEntry> _scores = new List<VkGameScoreEntry>();
        private readonly IVkGameStartupService _startupService;
        private readonly IVkGameBackendClient _backendClient;
        private readonly VkGameFlowSettings _settings;

        public VkScoreService(
            IVkGameStartupService startupService,
            IVkGameBackendClient backendClient,
            VkGameFlowSettings settings)
        {
            _startupService = startupService;
            _backendClient = backendClient;
            _settings = settings;
        }

        public async UniTask SubmitScoreAsync(string gameId, int score, CancellationToken cancellationToken = default)
        {
            var session = await _startupService.InitializeAsync(cancellationToken);
            var normalizedGameId = string.IsNullOrWhiteSpace(gameId) ? session.game_id : gameId;

            UpsertScore(normalizedGameId, score);

            await _backendClient.SubmitScoreAsync(
                new VkGameScoreSubmitRequest
                {
                    chat_bot_id = session.chat_bot_id,
                    full_name = session.full_name,
                    vk_id = session.vk_id,
                    save_json = BuildSaveJson(),
                    scores = _scores.ToArray()
                },
                cancellationToken);
        }

        private void UpsertScore(string gameId, int score)
        {
            for (var i = 0; i < _scores.Count; i++)
            {
                if (_scores[i].game_id != gameId)
                    continue;

                if (!_settings.keepBestScore || score > _scores[i].score)
                    _scores[i].score = score;

                return;
            }

            _scores.Add(new VkGameScoreEntry
            {
                game_id = gameId,
                score = score
            });
        }

        private string BuildSaveJson()
        {
            var builder = new StringBuilder();
            builder.Append('{');

            for (var i = 0; i < _scores.Count; i++)
            {
                if (i > 0)
                    builder.Append(',');

                builder.Append('"');
                builder.Append(EscapeJson(_scores[i].game_id));
                builder.Append("\":");
                builder.Append(_scores[i].score.ToString(CultureInfo.InvariantCulture));
            }

            builder.Append('}');
            return builder.ToString();
        }

        private string EscapeJson(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            return value
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"");
        }
    }
}
