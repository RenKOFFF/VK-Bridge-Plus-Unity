mergeInto(LibraryManager.library, {
  VKBridgeUnity_InitGameObject: function (gameObjectNamePtr) {
    window.VKBridgeUnityGameObject = UTF8ToString(gameObjectNamePtr);
  },

  VKBridgeUnity_Send: function (requestIdPtr, methodPtr, parametersJsonPtr) {
    var requestId = UTF8ToString(requestIdPtr);
    var method = UTF8ToString(methodPtr);
    var parametersJson = UTF8ToString(parametersJsonPtr);
    var parameters = {};

    try {
      parameters = parametersJson ? JSON.parse(parametersJson) : {};
    } catch (error) {
      VKBridgeUnity_SendError(requestId, "Invalid VK Bridge parameters JSON: " + error.message);
      return;
    }

    if (!window.vkBridge || typeof window.vkBridge.send !== "function") {
      VKBridgeUnity_SendError(requestId, "window.vkBridge is not available. Add @vkontakte/vk-bridge to the WebGL template.");
      return;
    }

    window.vkBridge
      .send(method, parameters)
      .then(function (data) {
        VKBridgeUnity_SendSuccess(requestId, JSON.stringify(data || {}));
      })
      .catch(function (error) {
        var message = error && error.message ? error.message : JSON.stringify(error || {});
        VKBridgeUnity_SendError(requestId, message);
      });
  }
});

function VKBridgeUnity_SendSuccess(requestId, data) {
  VKBridgeUnity_SendMessage("HandleVkBridgeSuccess", {
    requestId: requestId,
    data: data || "{}"
  });
}

function VKBridgeUnity_SendError(requestId, error) {
  VKBridgeUnity_SendMessage("HandleVkBridgeError", {
    requestId: requestId,
    error: error || "VK Bridge request failed."
  });
}

function VKBridgeUnity_SendMessage(method, payload) {
  var gameObjectName = window.VKBridgeUnityGameObject;
  var message = JSON.stringify(payload || {});

  if (!gameObjectName) {
    console.error("VK Bridge + Unity Unity GameObject is not initialized.");
    return;
  }

  if (typeof unityInstance !== "undefined" && unityInstance.SendMessage) {
    unityInstance.SendMessage(gameObjectName, method, message);
    return;
  }

  if (typeof gameInstance !== "undefined" && gameInstance.SendMessage) {
    gameInstance.SendMessage(gameObjectName, method, message);
    return;
  }

  if (typeof SendMessage !== "undefined") {
    SendMessage(gameObjectName, method, message);
    return;
  }

  console.error("Unity SendMessage is not available for VK Bridge + Unity.");
}

