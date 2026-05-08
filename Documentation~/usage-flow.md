# Примеры использования

## Инициализация

Вызовите `InitializeAsync` перед остальными методами SDK:

```csharp
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity;
using UnityEngine;

public sealed class VkBootstrap : MonoBehaviour
{
    private async UniTaskVoid Start()
    {
        await VkBridge.InitializeAsync();
    }
}
```

## Профиль пользователя

```csharp
await VkBridge.InitializeAsync();

var user = await VkBridge.User.GetProfileAsync();
Debug.Log(user.first_name);
```

## Storage

Запись:

```csharp
await VkBridge.Storage.SetAsync("save", saveJson);
```

Чтение:

```csharp
var saveJson = await VkBridge.Storage.GetAsync("save");
```

VK Bridge Storage подходит для небольших клиентских данных. Для важных сохранений, валюты, рейтингов и античита нужен backend.

## Данные запуска

```csharp
var launch = VkBridge.BotLaunch.GetLaunchContext();

Debug.Log(launch.hash);
Debug.Log(launch.sign);
Debug.Log(launch.userId);
```

Если приложение запускается из чат-бота, отправьте `launch.rawLaunchParams` на backend. Backend должен проверить `sign` и вернуть игре нужные данные.

## Raw-вызов VK Bridge

Если нужного метода еще нет в SDK:

```csharp
var resultJson = await VkBridge.Raw.SendAsync(
    "VKWebAppSomeMethod",
    "{\"some_param\":\"value\"}");
```

## Использование без статики

```csharp
var config = new VkBridgeConfig();
IVkBridge bridge = VkBridgeFactory.Create(config);

await bridge.InitializeAsync();

var user = await bridge.User.GetProfileAsync();
```

Такой вариант удобен, если в проекте используется DI.
