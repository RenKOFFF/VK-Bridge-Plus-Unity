using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Renkoff.VKBridgeUnity.Serialization;

namespace Renkoff.VKBridgeUnity.Transport
{
    public sealed class WebGLVkBridgeTransport : IVkBridgeTransport
    {
        private const string GameObjectName = "VKBridgeUnityWebGLHost";
        private readonly Dictionary<string, UniTaskCompletionSource<string>> _pendingRequests = new Dictionary<string, UniTaskCompletionSource<string>>();

        public WebGLVkBridgeTransport()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var hostObject = new GameObject(GameObjectName);
            UnityEngine.Object.DontDestroyOnLoad(hostObject);
            var host = hostObject.AddComponent<WebGLVkBridgeHost>();
            host.Initialize(this);
            VKBridgeUnity_InitGameObject(GameObjectName);
#endif
        }

        public UniTask<string> SendAsync(string method, string parametersJson, CancellationToken cancellationToken = default)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var requestId = Guid.NewGuid().ToString("N");
            var completionSource = new UniTaskCompletionSource<string>();
            _pendingRequests.Add(requestId, completionSource);

            if (cancellationToken.CanBeCanceled)
            {
                cancellationToken.Register(() =>
                {
                    if (_pendingRequests.Remove(requestId))
                        completionSource.TrySetCanceled(cancellationToken);
                });
            }

            VKBridgeUnity_Send(requestId, method, string.IsNullOrEmpty(parametersJson) ? "{}" : parametersJson);
            return completionSource.Task;
#else
            var completionSource = new UniTaskCompletionSource<string>();
            completionSource.TrySetException(new PlatformNotSupportedException("WebGL VK Bridge transport is available only in Unity WebGL builds."));
            return completionSource.Task;
#endif
        }

        internal void HandleSuccess(string json)
        {
            var payload = VkBridgeJson.FromJson<WebGLVkBridgeCallbackPayload>(json);
            if (payload == null || string.IsNullOrEmpty(payload.requestId))
                return;

            if (!_pendingRequests.TryGetValue(payload.requestId, out var completionSource))
                return;

            _pendingRequests.Remove(payload.requestId);
            completionSource.TrySetResult(payload.data ?? "{}");
        }

        internal void HandleError(string json)
        {
            var payload = VkBridgeJson.FromJson<WebGLVkBridgeCallbackPayload>(json);
            if (payload == null || string.IsNullOrEmpty(payload.requestId))
                return;

            if (!_pendingRequests.TryGetValue(payload.requestId, out var completionSource))
                return;

            _pendingRequests.Remove(payload.requestId);
            completionSource.TrySetException(new InvalidOperationException(payload.error ?? "VK Bridge request failed."));
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        private static extern void VKBridgeUnity_InitGameObject(string gameObjectName);

        [DllImport("__Internal")]
        private static extern void VKBridgeUnity_Send(string requestId, string method, string parametersJson);
#endif
    }
}

