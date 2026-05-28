using System;

namespace Renkoff.VKBridgeUnity.AppServices
{
    [Serializable]
    public sealed class VkAppSession
    {
        public string chat_bot_id;
        public string full_name;
        public int vk_id;
        public string game_id;
        public string game_type;
        public string launch_hash;
        public string raw_launch_params;
        public string raw_bot_payload_json;
    }

    public sealed class VkParsedLaunchData
    {
        public string chatBotId;
        public string gameId;
        public string gameType;
    }
}
