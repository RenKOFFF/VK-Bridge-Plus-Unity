using System;
using UnityEngine;

namespace Renkoff.VKBridgeUnity.Models
{
    [Serializable]
    public sealed class VkLaunchContext
    {
        public string rawUrl;
        public string rawLaunchParams;
        public string hash;
        public string sign;
        public string userId;
        public string appId;
        public string platform;
        public string language;

        public static VkLaunchContext FromCurrentUrl()
        {
            var url = Application.absoluteURL ?? string.Empty;
            return FromUrl(url);
        }

        public static VkLaunchContext FromUrl(string url)
        {
            var context = new VkLaunchContext
            {
                rawUrl = url ?? string.Empty
            };

            var query = ExtractQuery(context.rawUrl);
            context.rawLaunchParams = query;
            context.hash = GetQueryValue(query, "hash");
            context.sign = GetQueryValue(query, "sign");
            context.userId = GetQueryValue(query, "vk_user_id");
            context.appId = GetQueryValue(query, "vk_app_id");
            context.platform = GetQueryValue(query, "vk_platform");
            context.language = GetQueryValue(query, "vk_language");
            return context;
        }

        private static string ExtractQuery(string url)
        {
            if (string.IsNullOrEmpty(url))
                return string.Empty;

            var questionIndex = url.IndexOf('?');
            if (questionIndex < 0 || questionIndex == url.Length - 1)
                return string.Empty;

            var query = url.Substring(questionIndex + 1);
            var hashIndex = query.IndexOf('#');
            return hashIndex >= 0 ? query.Substring(0, hashIndex) : query;
        }

        private static string GetQueryValue(string query, string key)
        {
            if (string.IsNullOrEmpty(query) || string.IsNullOrEmpty(key))
                return string.Empty;

            var pairs = query.Split('&');
            for (var i = 0; i < pairs.Length; i++)
            {
                var pair = pairs[i];
                var equalsIndex = pair.IndexOf('=');
                var pairKey = equalsIndex >= 0 ? pair.Substring(0, equalsIndex) : pair;
                if (pairKey != key)
                    continue;

                var value = equalsIndex >= 0 ? pair.Substring(equalsIndex + 1) : string.Empty;
                return Uri.UnescapeDataString(value.Replace("+", " "));
            }

            return string.Empty;
        }
    }
}

