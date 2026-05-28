# VContainer-интеграция VK

Этот sample показывает только подключение готовых runtime-сервисов SDK к VContainer.

Вся базовая логика инициализации VK и чтения launch data находится в `Runtime/AppServices`.
Регистрация на конкретном backend и отправка результатов должны жить в проекте или отдельном интеграционном модуле.

## Что входит в sample

- `VContainerIntegration` - extension-регистрация `RegisterVkServices(...)`.

Базовые сервисы находятся в основном ассете:

- `VkAppStartupService` - инициализация SDK, чтение VK-профиля и launch data.
- `VkLaunchDataParser` - парсинг `chat_bot_id`, `game_id`, `game_type`.
- `VkAppSessionStore` - временное хранилище текущей VK-сессии.
- `VkAppServicesSettings` / `VkAppServicesOptions` - настройки mock-профиля и fallback-значений.

## Настройка

1. Импортируйте sample через Package Manager.
2. Создайте asset настроек: `Create -> VK Bridge -> App Services Settings`.
3. Заполните в asset:
   - `manualChatBotId` для локальных тестов;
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

Отправку рекорда лучше реализовывать в проекте, потому что backend-контракт,
формула очков и правило количества попыток относятся к конкретной игре.
SDK дает готовую `VkAppSession`, из которой можно взять `vk_id`, ФИО,
launch params и данные запуска.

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
            fallbackGameType = "default"
        };

        _services = VkAppServicesFactory.Create(options);
        await _services.Startup.InitializeAsync();
    }
}
```

Для Zenject идея та же: installer должен забиндить `VkAppServicesOptions`, `IVkBridge`,
`IVkAppStartupService`, `IVkAppSessionStore` и остальные базовые runtime-сервисы из
`Renkoff.VKBridgeUnity.AppServices`.

## Пример payload регистрации проекта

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

## Пример payload рекорда проекта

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

Эти payload не отправляются SDK автоматически. Это пример того, какие данные проект может собрать из `VkAppSession` и отправить в свой backend.

## Рекомендация по id

Для production лучше брать `chat_bot_id` из данных запуска, которые создает бот/backend. Ручной `manualChatBotId` полезен как fallback для QA и локального тестирования, но backend не должен доверять ему без проверки VK launch signature.

Рекомендуемая схема:

- production: `preferBotLaunchId = true`, id приходит из launch data;
- QA/local: заполнен `manualChatBotId`;
- backend: регистрация идемпотентная, ключом можно считать пару `chat_bot_id` плюс `vk_id`.
