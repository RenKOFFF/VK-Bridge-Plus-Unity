# Установка

## Через manifest.json

Откройте `Packages/manifest.json` и добавьте зависимости:

```json
{
  "dependencies": {
    "com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask",
    "com.renkoff.vkbridge-unity": "https://github.com/RenKOFFF/VK-Bridge-Plus-Unity.git#v0.1.1"
  }
}
```

## Через Unity Package Manager

Сначала установите UniTask:

```text
https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask
```

Потом установите SDK:

```text
https://github.com/RenKOFFF/VK-Bridge-Plus-Unity.git#v0.1.1
```

## Быстрый старт

```csharp
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity;
using UnityEngine;

public sealed class VkBootstrap : MonoBehaviour
{
    private async UniTaskVoid Start()
    {
        await VkBridge.InitializeAsync();

        var user = await VkBridge.User.GetProfileAsync();
        Debug.Log($"Hello, {user.first_name}");
    }
}
```

## WebGL template

В WebGL билде должен быть доступен `window.vkBridge`. Это объект из JavaScript SDK VK Bridge.

Самый простой способ - установить готовый template из меню Unity:

```text
Tools/VK Bridge + Unity/Install WebGL Template
```

Затем выберите template `VKBridgeUnity` в настройках WebGL Player.

Подробнее: [WebGL template](webgl-template.md).
