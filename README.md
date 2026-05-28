# VK Bridge + Unity

SDK для запуска Unity WebGL игры как VK Mini App.

Минимальный пример:

```csharp
await VkBridge.InitializeAsync();
var user = await VkBridge.User.GetProfileAsync();
```

Если в проекте есть DI, можно работать через `IVkBridge`:

```csharp
var bridge = VkBridgeFactory.Create();
await bridge.InitializeAsync();
```

## Что уже есть

- Инициализация VK Bridge.
- Получение профиля пользователя.
- Чтение и запись VK Bridge Storage.
- Чтение launch params и `hash` из запуска приложения.
- Готовые runtime-сервисы поверх VK Bridge: стартовая инициализация, сбор VK-сессии, регистрация на backend и отправка рекордов.
- Mock-режим для Unity Editor с настраиваемым тестовым VK-профилем.
- WebGL-мост через `.jslib`.

## Готовый стартовый сервис

Если проекту нужен типовой стартовый флоу, используйте `VkAppStartupService` из `Renkoff.VKBridgeUnity.AppServices`.

```csharp
using Renkoff.VKBridgeUnity.AppServices;

var options = new VkAppServicesOptions
{
    fallbackGameId = "test_game",
    registrationEndpointUrl = "https://example.com/vk/register",
    recordEndpointUrl = "https://example.com/vk/score"
};

var services = VkAppServicesFactory.Create(options);
await services.Startup.InitializeAsync();
await services.Score.SubmitScoreAsync("test_game", 100);
```

Для DI-контейнеров регистрируйте эти же runtime-сервисы напрямую. VContainer-пример лежит в `Samples~/VContainerIntegration`.

## Тестовый профиль в Editor

В mock-режиме `VKWebAppGetUserInfo` возвращает профиль из `VkBridgeConfig.MockUserInfo`.

```csharp
var bridge = VkBridgeFactory.Create(
    new VkBridgeConfig
    {
        MockUserInfo = new VkBridgeMockUserInfo
        {
            id = 1,
            first_name = "VK",
            last_name = "Tester",
            photo_100 = "",
            photo_200 = ""
        }
    });
```

Если используете `VkAppServicesSettings`, эти же поля доступны в asset настроек.

## Установка

В `Packages/manifest.json` добавьте UniTask:

```json
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask"
```

Затем добавьте SDK:

```text
https://github.com/<owner>/<repo>.git#v0.1.0
```

## Документация

- [Установка](Documentation~/setup.md)
- [Как устроен SDK](Documentation~/architecture.md)
- [Примеры использования](Documentation~/usage-flow.md)
- [Запуск из чат-бота](Documentation~/bot-flow.md)
- [Хостинг и тестирование](Documentation~/hosting.md)
- [WebGL template](Documentation~/webgl-template.md)
