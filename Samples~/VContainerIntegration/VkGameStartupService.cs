using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public sealed class VkGameStartupService : IVkGameStartupService
    {
        private readonly IVkBridge _bridge;
        private readonly IVkBotLaunchDataParser _botLaunchDataParser;
        private readonly IVkGameBackendClient _backendClient;
        private readonly IVkGameSessionStore _sessionStore;
        private readonly VkGameFlowSettings _settings;

        public VkGameStartupService(
            IVkBridge bridge,
            IVkBotLaunchDataParser botLaunchDataParser,
            IVkGameBackendClient backendClient,
            IVkGameSessionStore sessionStore,
            VkGameFlowSettings settings)
        {
            _bridge = bridge;
            _botLaunchDataParser = botLaunchDataParser;
            _backendClient = backendClient;
            _sessionStore = sessionStore;
            _settings = settings;
        }

        public async UniTask<VkGameSession> InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_sessionStore.HasSession)
                return _sessionStore.Current;

            await _bridge.InitializeAsync(cancellationToken);

            var vkUser = await _bridge.User.GetProfileAsync(cancellationToken);
            var botPayload = await _bridge.BotLaunch.ResolveAsync(cancellationToken);
            var botData = _botLaunchDataParser.Parse(botPayload, _settings);

            var session = new VkGameSession
            {
                chat_bot_id = botData.chatBotId,
                full_name = BuildFullName(vkUser),
                vk_id = vkUser != null ? vkUser.id : 0,
                game_id = botData.gameId,
                game_type = botData.gameType,
                launch_hash = botPayload != null ? botPayload.hash : string.Empty,
                raw_launch_params = botPayload != null ? botPayload.rawLaunchParams : string.Empty,
                raw_bot_payload_json = botPayload != null ? botPayload.resolvedPayloadJson : string.Empty
            };

            await _backendClient.RegisterAsync(
                new VkGameRegistrationRequest
                {
                    chat_bot_id = session.chat_bot_id,
                    full_name = session.full_name,
                    vk_id = session.vk_id,
                    game_id = session.game_id,
                    game_type = session.game_type,
                    launch_hash = session.launch_hash,
                    raw_launch_params = session.raw_launch_params
                },
                cancellationToken);

            _sessionStore.Set(session);

            return session;
        }

        private string BuildFullName(VkUserInfo user)
        {
            if (user == null)
                return string.Empty;

            return (user.first_name + " " + user.last_name).Trim();
        }
    }
}
