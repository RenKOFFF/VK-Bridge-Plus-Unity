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

    [Serializable]
    public sealed class VkAppScoreEntry
    {
        public string game_id;
        public int score;
    }

    [Serializable]
    public sealed class VkAppRegistrationRequest
    {
        public string chat_bot_id;
        public string full_name;
        public int vk_id;
        public string game_id;
        public string game_type;
        public string launch_hash;
        public string raw_launch_params;
    }

    [Serializable]
    public sealed class VkAppScoreSubmitRequest
    {
        public string chat_bot_id;
        public string full_name;
        public int vk_id;
        public string save_json;
        public VkAppScoreEntry[] scores;
    }

    public sealed class VkParsedLaunchData
    {
        public string chatBotId;
        public string gameId;
        public string gameType;
    }
}
