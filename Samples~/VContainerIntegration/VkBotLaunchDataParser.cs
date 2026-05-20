using System;
using Renkoff.VKBridgeUnity.Models;
using UnityEngine;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public sealed class VkBotLaunchDataParser : IVkBotLaunchDataParser
    {
        public VkParsedBotLaunchData Parse(VkBotLaunchPayload payload, VkGameFlowSettings settings)
        {
            var data = new VkParsedBotLaunchData
            {
                chatBotId = string.Empty,
                gameId = string.Empty,
                gameType = string.Empty
            };

            if (payload != null)
            {
                ApplyJsonPayload(data, payload.resolvedPayloadJson);
                ApplyQueryPayload(data, payload.hash);
                ApplyQueryPayload(data, payload.rawLaunchParams);
            }

            if (settings.preferBotLaunchId)
                data.chatBotId = FirstNotEmpty(data.chatBotId, settings.manualChatBotId);
            else
                data.chatBotId = FirstNotEmpty(settings.manualChatBotId, data.chatBotId);

            data.gameId = FirstNotEmpty(data.gameId, settings.fallbackGameId);
            data.gameType = FirstNotEmpty(data.gameType, settings.fallbackGameType);
            return data;
        }

        private void ApplyJsonPayload(VkParsedBotLaunchData data, string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return;

            var parsed = JsonUtility.FromJson<BotPayloadJson>(json);
            if (parsed == null)
                return;

            data.chatBotId = FirstNotEmpty(data.chatBotId, parsed.chat_bot_id, parsed.chatBotId, parsed.bot_id);
            data.gameId = FirstNotEmpty(data.gameId, parsed.game_id, parsed.gameId);
            data.gameType = FirstNotEmpty(data.gameType, parsed.game_type, parsed.gameType);
        }

        private void ApplyQueryPayload(VkParsedBotLaunchData data, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return;

            data.chatBotId = FirstNotEmpty(
                data.chatBotId,
                GetQueryValue(query, "chat_bot_id"),
                GetQueryValue(query, "chatbot_id"),
                GetQueryValue(query, "bot_id"),
                GetQueryValue(query, "id"));

            data.gameId = FirstNotEmpty(
                data.gameId,
                GetQueryValue(query, "game_id"),
                GetQueryValue(query, "gameId"),
                GetQueryValue(query, "game"));

            data.gameType = FirstNotEmpty(
                data.gameType,
                GetQueryValue(query, "game_type"),
                GetQueryValue(query, "gameType"),
                GetQueryValue(query, "type"));
        }

        private string GetQueryValue(string query, string key)
        {
            var normalizedQuery = query.TrimStart('#', '?');
            var questionIndex = normalizedQuery.IndexOf('?');
            if (questionIndex >= 0 && questionIndex < normalizedQuery.Length - 1)
                normalizedQuery = normalizedQuery.Substring(questionIndex + 1);

            var pairs = normalizedQuery.Split('&');
            for (var i = 0; i < pairs.Length; i++)
            {
                var pair = pairs[i];
                var equalsIndex = pair.IndexOf('=');
                var pairKey = equalsIndex >= 0 ? pair.Substring(0, equalsIndex) : pair;
                if (!string.Equals(pairKey, key, StringComparison.Ordinal))
                    continue;

                var value = equalsIndex >= 0 ? pair.Substring(equalsIndex + 1) : string.Empty;
                return Uri.UnescapeDataString(value.Replace("+", " "));
            }

            return string.Empty;
        }

        private string FirstNotEmpty(params string[] values)
        {
            for (var i = 0; i < values.Length; i++)
            {
                if (!string.IsNullOrWhiteSpace(values[i]))
                    return values[i];
            }

            return string.Empty;
        }

        [Serializable]
        private sealed class BotPayloadJson
        {
            public string chat_bot_id;
            public string chatBotId;
            public string bot_id;
            public string game_id;
            public string gameId;
            public string game_type;
            public string gameType;
        }
    }
}
