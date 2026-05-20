using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Renkoff.VKBridgeUnity.Samples.VContainerIntegration
{
    public sealed class VkGameBackendClient : IVkGameBackendClient
    {
        private readonly VkGameFlowSettings _settings;

        public VkGameBackendClient(VkGameFlowSettings settings)
        {
            _settings = settings;
        }

        public UniTask RegisterAsync(VkGameRegistrationRequest payload, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.registrationEndpointUrl))
            {
                Debug.Log("Endpoint регистрации VK-игры не задан. Payload не отправлен: " + JsonUtility.ToJson(payload));
                return UniTask.CompletedTask;
            }

            return PostJsonAsync(_settings.registrationEndpointUrl, JsonUtility.ToJson(payload), cancellationToken);
        }

        public UniTask SubmitScoreAsync(VkGameScoreSubmitRequest payload, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_settings.recordEndpointUrl))
            {
                Debug.Log("Endpoint рекордов VK-игры не задан. Payload не отправлен: " + JsonUtility.ToJson(payload));
                return UniTask.CompletedTask;
            }

            return PostJsonAsync(_settings.recordEndpointUrl, JsonUtility.ToJson(payload), cancellationToken);
        }

        private async UniTask PostJsonAsync(string url, string json, CancellationToken cancellationToken)
        {
            using (var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
            {
                var body = Encoding.UTF8.GetBytes(json);
                request.uploadHandler = new UploadHandlerRaw(body);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                await request.SendWebRequest().ToUniTask(cancellationToken: cancellationToken);

#if UNITY_2020_2_OR_NEWER
                if (request.result != UnityWebRequest.Result.Success)
#else
                if (request.isHttpError || request.isNetworkError)
#endif
                {
                    throw new InvalidOperationException(
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "Запрос к backend VK-игры завершился ошибкой: {0} {1}. Ответ: {2}",
                            request.responseCode,
                            request.error,
                            request.downloadHandler != null ? request.downloadHandler.text : string.Empty));
                }
            }
        }
    }
}
