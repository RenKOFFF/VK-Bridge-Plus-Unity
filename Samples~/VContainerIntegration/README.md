# VContainer-интеграция VK игрового флоу

Этот sample рассчитан на игровой проект, куда импортирован пакет `com.renkoff.vkbridge-unity` и установлен VContainer.

Главная идея: VK Bridge регистрируется в основном `ProjectLifetimeScope`, а порядок запуска контролируется главным bootstrap-классом проекта. В sample нет отдельного автостартующего bootstrapper, потому что VK-инициализация должна быть явным шагом до загрузки следующей сцены.

## Что входит

- `VkGameVContainerExtensions` - один extension-метод `RegisterVkGameServices(...)` для регистрации всех VK-сервисов.
- `VkGameFlowSettings` - `ScriptableObject` с настройками endpoints, fallback game id/type и id из чат-бота.
- `VkGameStartupService` - инициализирует VK Bridge, читает VK-профиль, данные запуска из чат-бота и отправляет регистрацию.
- `VkScoreService` - принимает рекорды игры и отправляет save payload на backend.
- `VkGameSessionStore` - временное хранилище данных текущей игровой сессии.
- `VkBotLaunchDataParser` - достает `chat_bot_id`, `game_id` и `game_type` из bot payload/hash/launch params.
- `VkGameBackendClient` - отправляет JSON на endpoints backend.

## Настройка

1. Импортируйте sample через Package Manager.
2. Создайте asset настроек: `Create -> VK Bridge -> Game Flow Settings`.
3. Заполните в asset:
   - `manualChatBotId` для локальных тестов;
   - `registrationEndpointUrl` для регистрации;
   - `recordEndpointUrl` для отправки рекордов;
   - `fallbackGameId` и `fallbackGameType` для запуска без данных от бота.
4. В вашем `ProjectLifetimeScope` вызовите `builder.RegisterVkGameServices(vkSettings)`.

## ProjectLifetimeScope

```csharp
using Renkoff.VKBridgeUnity.Samples.VContainerIntegration;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public sealed class ProjectLifetimeScope : LifetimeScope
{
    [SerializeField] private VkGameFlowSettings vkSettings;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterVkGameServices(vkSettings);

        builder.Register<ISceneLoaderService, SceneLoaderService>(Lifetime.Singleton);
        builder.RegisterEntryPoint<ProjectBootstrap>();
    }
}
```

## Главный bootstrap проекта

VK-инициализация должна быть частью основного bootstrap-флоу, а не независимым entry point:

```csharp
using System.Threading;
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Samples.VContainerIntegration;
using VContainer.Unity;

public sealed class ProjectBootstrap : IAsyncStartable
{
    private readonly IVkGameStartupService _vkStartupService;
    private readonly ISceneLoaderService _sceneLoaderService;

    public ProjectBootstrap(
        IVkGameStartupService vkStartupService,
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

Так порядок остается явным: сначала VK Bridge, профиль VK, данные запуска и регистрация, затем загрузка следующей сцены.

## Отправка рекорда

Любой игровой сервис может получить отправку рекордов через DI:

```csharp
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Samples.VContainerIntegration;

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
