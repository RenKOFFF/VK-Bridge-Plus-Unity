using System;
using System.Globalization;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace Renkoff.VKBridgeUnity.AppServices
{
    public sealed class VkBackendClient : IVkBackendClient
    {
        private readonly VkAppServicesOptions _options;

        public VkBackendClient(VkAppServicesOptions options)
        {
            _options = options ?? new VkAppServicesOptions();
        }

        public UniTask RegisterAsync(VkAppRegistrationRequest payload, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_options.registrationEndpointUrl))
            {
                Debug.Log("Endpoint регистрации VK-приложения не задан. Payload не отправлен: " + JsonUtility.ToJson(payload));
                return UniTask.CompletedTask;
            }

            return PostJsonAsync(_options.registrationEndpointUrl, JsonUtility.ToJson(payload), cancellationToken);
        }

        public UniTask SubmitScoreAsync(VkAppScoreSubmitRequest payload, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(_options.recordEndpointUrl))
            {
                Debug.Log("Endpoint рекордов VK-приложения не задан. Payload не отправлен: " + JsonUtility.ToJson(payload));
                return UniTask.CompletedTask;
            }

            return PostJsonAsync(_options.recordEndpointUrl, JsonUtility.ToJson(payload), cancellationToken);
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
                            "Запрос к backend VK-приложения завершился ошибкой: {0} {1}. Ответ: {2}",
                            request.responseCode,
                            request.error,
                            request.downloadHandler != null ? request.downloadHandler.text : string.Empty));
                }
            }
        }
    }
}
