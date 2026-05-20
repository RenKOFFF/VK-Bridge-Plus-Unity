using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity;
using Renkoff.VKBridgeUnity.Models;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public sealed class VkAppStartupService : IVkAppStartupService
    {
        private readonly IVkBridge _bridge;
        private readonly IVkLaunchDataParser _launchDataParser;
        private readonly IVkBackendClient _backendClient;
        private readonly IVkAppSessionStore _sessionStore;
        private readonly VkAppServicesOptions _options;

        public VkAppStartupService(
            IVkBridge bridge,
            IVkLaunchDataParser launchDataParser,
            IVkBackendClient backendClient,
            IVkAppSessionStore sessionStore,
            VkAppServicesOptions options)
        {
            _bridge = bridge;
            _launchDataParser = launchDataParser;
            _backendClient = backendClient;
            _sessionStore = sessionStore;
            _options = options ?? new VkAppServicesOptions();
        }

        public async UniTask<VkAppSession> InitializeAsync(CancellationToken cancellationToken = default)
        {
            if (_sessionStore.HasSession)
                return _sessionStore.Current;

            await _bridge.InitializeAsync(cancellationToken);

            var vkUser = await _bridge.User.GetProfileAsync(cancellationToken);
            var botPayload = await _bridge.BotLaunch.ResolveAsync(cancellationToken);
            var launchData = _launchDataParser.Parse(botPayload, _options);

            var session = new VkAppSession
            {
                chat_bot_id = launchData.chatBotId,
                full_name = BuildFullName(vkUser),
                vk_id = vkUser != null ? vkUser.id : 0,
                game_id = launchData.gameId,
                game_type = launchData.gameType,
                launch_hash = botPayload != null ? botPayload.hash : string.Empty,
                raw_launch_params = botPayload != null ? botPayload.rawLaunchParams : string.Empty,
                raw_bot_payload_json = botPayload != null ? botPayload.resolvedPayloadJson : string.Empty
            };

            await _backendClient.RegisterAsync(
                new VkAppRegistrationRequest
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
