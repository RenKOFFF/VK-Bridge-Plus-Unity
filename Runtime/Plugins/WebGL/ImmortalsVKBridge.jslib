mergeInto(LibraryManager.library, {
  VKBridgeUnity_InitGameObject: function (gameObjectNamePtr) {
    window.VKBridgeUnityGameObject = UTF8ToString(gameObjectNamePtr);
  },

  VKBridgeUnity_Send: function (requestIdPtr, methodPtr, parametersJsonPtr) {
    var requestId = UTF8ToString(requestIdPtr);
    var method = UTF8ToString(methodPtr);
    var parametersJson = UTF8ToString(parametersJsonPtr);
    var parameters = {};

    function sendMessage(callbackMethod, payload) {
      var gameObjectName = window.VKBridgeUnityGameObject;
      var message = JSON.stringify(payload || {});

      if (!gameObjectName) {
        console.error("VK Bridge + Unity GameObject is not initialized.");
        return;
      }

      if (typeof unityInstance !== "undefined" && unityInstance.SendMessage) {
        unityInstance.SendMessage(gameObjectName, callbackMethod, message);
        return;
      }

      if (typeof gameInstance !== "undefined" && gameInstance.SendMessage) {
        gameInstance.SendMessage(gameObjectName, callbackMethod, message);
        return;
      }

      if (typeof SendMessage !== "undefined") {
        SendMessage(gameObjectName, callbackMethod, message);
        return;
      }

      console.error("Unity SendMessage is not available for VK Bridge + Unity.");
    }

    function sendSuccess(data) {
      sendMessage("HandleVkBridgeSuccess", {
        requestId: requestId,
        data: data || "{}"
      });
    }

    function sendError(error) {
      sendMessage("HandleVkBridgeError", {
        requestId: requestId,
        error: error || "VK Bridge request failed."
      });
    }

    try {
      parameters = parametersJson ? JSON.parse(parametersJson) : {};
    } catch (error) {
      sendError("Invalid VK Bridge parameters JSON: " + error.message);
      return;
    }

    if (!window.vkBridge || typeof window.vkBridge.send !== "function") {
      sendError("window.vkBridge is not available. Add @vkontakte/vk-bridge to the WebGL template.");
      return;
    }

    window.vkBridge
      .send(method, parameters)
      .then(function (data) {
        sendSuccess(JSON.stringify(data || {}));
      })
      .catch(function (error) {
        var message = error && error.message ? error.message : JSON.stringify(error || {});
        sendError(message);
      });
  }
});

