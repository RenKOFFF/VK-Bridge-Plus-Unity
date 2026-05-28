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
        private readonly IVkAppSessionStore _sessionStore;
        private readonly VkAppServicesOptions _options;

        public VkAppStartupService(
            IVkBridge bridge,
            IVkLaunchDataParser launchDataParser,
            IVkAppSessionStore sessionStore,
            VkAppServicesOptions options)
        {
            _bridge = bridge;
            _launchDataParser = launchDataParser;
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
