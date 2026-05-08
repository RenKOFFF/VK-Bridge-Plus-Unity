using System;

namespace Renkoff.VKBridgeUnity.Transport
{
    [Serializable]
    internal sealed class WebGLVkBridgeCallbackPayload
    {
        public string requestId;
        public string data;
        public string error;
    }
}

