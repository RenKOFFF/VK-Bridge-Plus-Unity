mergeInto(LibraryManager.library, {
  VKBridgeUnity_InitGameObject: function (gameObjectNamePtr) {
    window.VKBridgeUnityGameObject = UTF8ToString(gameObjectNamePtr);
  },

  // Register callbacks with Emscripten so they survive linking in WebGL players.
  $VKBridgeUnity_SendSuccess: function (requestId, data) {
    SendMessage(window.VKBridgeUnityGameObject, "HandleVkBridgeSuccess",
      JSON.stringify({ requestId: requestId, data: data }));
  },

  $VKBridgeUnity_SendError: function (requestId, error) {
    SendMessage(window.VKBridgeUnityGameObject, "HandleVkBridgeError",
      JSON.stringify({ requestId: requestId, error: error || "VK Bridge request failed." }));
  },

  VKBridgeUnity_Send__deps: ["$VKBridgeUnity_SendSuccess", "$VKBridgeUnity_SendError"],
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
