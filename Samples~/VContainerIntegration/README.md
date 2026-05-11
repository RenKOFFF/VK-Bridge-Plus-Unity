# VContainer-интеграция игрового флоу

Этот sample рассчитан на проект, куда импортирован пакет `com.renkoff.vkbridge-unity` и установлен VContainer.

Главная идея: игровой проект работает через DI и интерфейсы, без обращения к `VkBridge` static.

## Что входит

- `VkBridgeGameLifetimeScope` - регистрирует VK Bridge, transport, настройки и игровые сервисы.
- `VkGameBootstrapper` - запускает стартовый флоу при старте сцены.
- `VkGameStartupService` - инициализирует VK Bridge, читает VK-профиль, данные запуска из чат-бота и отправляет регистрацию.
- `VkScoreService` - принимает рекорды игры и отправляет save payload на backend.
- `VkGameSessionStore` - временное хранилище данных текущей игровой сессии.
- `VkBotLaunchDataParser` - достает `chat_bot_id`, `game_id` и `game_type` из bot payload/hash/launch params.
- `VkGameBackendClient` - отправляет JSON на endpoints backend.

## Настройка сцены

1. Импортируйте sample через Package Manager.
2. Добавьте на сцену объект с `VkBridgeGameLifetimeScope`.
3. Добавьте на сцену объект с `VkGameBootstrapper`.
4. В `VkBridgeGameLifetimeScope` заполните:
   - `manualChatBotId` для локальных тестов;
   - `registrationEndpointUrl` для регистрации;
   - `recordEndpointUrl` для отправки рекордов;
   - `fallbackGameId` и `fallbackGameType` для запуска без данных от бота.

`VkBridgeGameLifetimeScope` сам регистрирует `VkGameBootstrapper` через `RegisterComponentInHierarchy`, поэтому отдельная ручная инъекция на bootstrapper не нужна.

## Использование из игрового кода

Любой игровой сервис может получить отправку рекордов через DI:

```csharp
using Cysharp.Threading.Tasks;
using Renkoff.VKBridgeUnity.Samples.VContainerGameFlow;
using VContainer;

public sealed class FinishGameController
{
    private readonly IVkScoreService _scoreService;

    [Inject]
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
