# VContainer-интеграция VK

Этот sample показывает только подключение готовых runtime-сервисов SDK к VContainer.

Вся логика инициализации VK, чтения launch data, регистрации и отправки рекордов находится в `Runtime/AppServices`. Поэтому пользователь VContainer, Zenject или ручной сборки получает одни и те же сервисы, а не переписывает VK-внутрянку заново.

## Что входит в sample

- `VContainerIntegration` - extension-регистрация `RegisterVkServices(...)`.

Все остальное находится в основном ассете:

- `VkAppStartupService` - инициализация SDK, чтение VK-профиля, launch data и регистрация.
- `VkScoreService` - отправка рекордов и формирование `save_json`.
- `VkLaunchDataParser` - парсинг `chat_bot_id`, `game_id`, `game_type`.
- `VkBackendClient` - POST JSON на backend.
- `VkAppSessionStore` - временное хранилище текущей VK-сессии.
- `VkAppServicesSettings` / `VkAppServicesOptions` - настройки endpoints и fallback-значений.

## Настройка

1. Импортируйте sample через Package Manager.
2. Создайте asset настроек: `Create -> VK Bridge -> App Services Settings`.
3. Заполните в asset:
   - `manualChatBotId` для локальных тестов;
   - `registrationEndpointUrl` для регистрации;
   - `recordEndpointUrl` для отправки рекордов;
   - `fallbackGameId` и `fallbackGameType` для запуска без данных от бота.
   - `mockUserInfo` для тестового VK-профиля в Editor/mock-режиме.
4. В `ProjectLifetimeScope` вызовите `builder.RegisterVkServices(vkSettings)`.

`mockUserInfo` влияет только на mock-транспорт. В WebGL внутри VK Mini App профиль приходит из настоящего `VKWebAppGetUserInfo`.

## ProjectLifetimeScope

```csharp
using Renkoff.VKBridgeUnity.AppServices;
using Renkoff.VKBridgeUnity.Samples.VContainerIntegration;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public sealed class ProjectLifetimeScope : LifetimeScope
{
    [SerializeField] private VkAppServicesSettings vkSettings;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterVkServices(vkSettings);

        builder.Register<ISceneLoaderService, SceneLoaderService>(Lifetime.Singleton);
        builder.RegisterEntryPoint<ProjectBootstrap>();
    }
}
```

## Главный bootstrap проекта

VK-инициализация должна быть явной частью основного bootstrap-флоу, если меню или игровая сцена зависят от готовой VK-сессии:

```csharp
using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.AppServices;
using VContainer.Unity;

public sealed class ProjectBootstrap : IAsyncStartable
{
    private readonly IVkAppStartupService _vkStartupService;
    private readonly ISceneLoaderService _sceneLoaderService;

    public ProjectBootstrap(
        IVkAppStartupService vkStartupService,
        ISceneLoaderService sceneLoaderService)
    {
        _vkStartupService = vkStartupService;
        _sceneLoaderService = sceneLoaderService;
    }

    public async UniTask StartAsync(CancellationToken cancellation)
    {
        await _vkStartupService.InitializeAsync(cancellation);
        await _sceneLoaderService.LoadSceneAsync("Menu", cancellation);
    }
}
```

## Отправка рекорда

```csharp
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.AppServices;

public sealed class FinishGameController
{
    private readonly IVkScoreService _scoreService;

    public FinishGameController(IVkScoreService scoreService)
    {
        _scoreService = scoreService;
    }

    public UniTask FinishAsync(string gameId, int score)
    {
        return _scoreService.SubmitScoreAsync(gameId, score);
    }
}
```

## Без VContainer

Ту же runtime-логику можно собрать вручную:

```csharp
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.AppServices;

public sealed class ManualVkStartup
{
    private VkAppServices _services;

    public async UniTask InitializeAsync()
    {
        var options = new VkAppServicesOptions
        {
            fallbackGameId = "test_game",
            fallbackGameType = "default",
            registrationEndpointUrl = "https://example.com/vk/register",
            recordEndpointUrl = "https://example.com/vk/score"
        };

        _services = VkAppServicesFactory.Create(options);
        await _services.Startup.InitializeAsync();
    }
}
```

Для Zenject идея та же: installer должен забиндить `VkAppServicesOptions`, `IVkBridge`, `IVkAppStartupService`, `IVkScoreService` и остальные runtime-сервисы из `Renkoff.VKBridgeUnity.AppServices`.

## Payload регистрации

```json
{
  "chat_bot_id": "bot-session-or-user-id",
  "full_name": "Имя Фамилия",
  "vk_id": 123,
  "game_id": "test_game",
  "game_type": "default",
  "launch_hash": "chat_bot_id=...&game_id=...",
  "raw_launch_params": "vk_user_id=..."
}
```

## Payload рекорда

```json
{
  "chat_bot_id": "bot-session-or-user-id",
  "full_name": "Имя Фамилия",
  "vk_id": 123,
  "save_json": "{\"test_game\":100}",
  "scores": [
    {
      "game_id": "test_game",
      "score": 100
    }
  ]
}
```

## Рекомендация по id

Для production лучше брать `chat_bot_id` из данных запуска, которые создает бот/backend. Ручной `manualChatBotId` полезен как fallback для QA и локального тестирования, но backend не должен доверять ему без проверки VK launch signature.

Рекомендуемая схема:

- production: `preferBotLaunchId = true`, id приходит из launch data;
- QA/local: заполнен `manualChatBotId`;
- backend: регистрация идемпотентная, ключом можно считать пару `chat_bot_id` плюс `vk_id`.
