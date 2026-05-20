using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public sealed class VkScoreService : IVkScoreService
    {
        private readonly List<VkAppScoreEntry> _scores = new List<VkAppScoreEntry>();
        private readonly IVkAppStartupService _startupService;
        private readonly IVkBackendClient _backendClient;
        private readonly VkAppServicesOptions _options;

        public VkScoreService(
            IVkAppStartupService startupService,
            IVkBackendClient backendClient,
            VkAppServicesOptions options)
        {
            _startupService = startupService;
            _backendClient = backendClient;
            _options = options ?? new VkAppServicesOptions();
        }

        public async UniTask SubmitScoreAsync(string gameId, int score, CancellationToken cancellationToken = default)
        {
            var session = await _startupService.InitializeAsync(cancellationToken);
            var normalizedGameId = string.IsNullOrWhiteSpace(gameId) ? session.game_id : gameId;

            UpsertScore(normalizedGameId, score);

            await _backendClient.SubmitScoreAsync(
                new VkAppScoreSubmitRequest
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

                if (!_options.keepBestScore || score > _scores[i].score)
                    _scores[i].score = score;

                return;
            }

            _scores.Add(new VkAppScoreEntry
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
