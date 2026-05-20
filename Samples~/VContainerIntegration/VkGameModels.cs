using System;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    [Serializable]
    public sealed class VkGameSession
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
    public sealed class VkGameScoreEntry
    {
        public string game_id;
        public int score;
    }

    [Serializable]
    public sealed class VkGameRegistrationRequest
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
    public sealed class VkGameScoreSubmitRequest
    {
        public string chat_bot_id;
        public string full_name;
        public int vk_id;
        public string save_json;
        public VkGameScoreEntry[] scores;
    }
}
