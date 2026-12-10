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
- Mock-режим для Unity Editor.
- WebGL-мост через `.jslib`.

## Установка

В `Packages/manifest.json` добавьте UniTask:

```json
"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask"
```

Затем добавьте SDK:

```text
https://github.com/RenKOFFF/VK-Bridge-Plus-Unity.git#v0.2.0
```

## Документация

- [Установка](Documentation~/setup.md)
- [Как устроен SDK](Documentation~/architecture.md)
- [Примеры использования](Documentation~/usage-flow.md)
- [Запуск из чат-бота](Documentation~/bot-flow.md)
- [Хостинг и тестирование](Documentation~/hosting.md)
- [WebGL template](Documentation~/webgl-template.md)
