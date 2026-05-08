using UnityEngine;

namespace Renkoff.VKBridgeUnity.Transport
{
    internal sealed class WebGLVkBridgeHost : MonoBehaviour
    {
        private WebGLVkBridgeTransport _transport;

        public void Initialize(WebGLVkBridgeTransport transport)
        {
            _transport = transport;
        }

        public void HandleVkBridgeSuccess(string json)
        {
            _transport?.HandleSuccess(json);
        }

        public void HandleVkBridgeError(string json)
        {
            _transport?.HandleError(json);
        }
    }
}

