# Как устроен SDK

Есть два способа использовать SDK.

Первый способ - через статический `VkBridge`:

```csharp
await VkBridge.InitializeAsync();
var user = await VkBridge.User.GetProfileAsync();
```

Второй способ - создать экземпляр вручную и передать его в свои классы:

```csharp
var bridge = VkBridgeFactory.Create(config);
await bridge.InitializeAsync();
```

## Что за что отвечает

- `VkBridge` - простой вход в SDK.
- `IVkBridge` - то же API, но в виде обычного объекта для DI.
- `User` - методы пользователя. Сейчас есть `GetProfileAsync`.
- `Storage` - чтение и запись VK Bridge Storage.
- `BotLaunch` - данные запуска приложения из чат-бота: `hash`, `sign`, launch params.
- `Raw` - прямой вызов `vkBridge.send`, если нужного метода еще нет в SDK.
- `VkAppStartupService` - готовый startup-сервис: инициализирует VK Bridge, получает профиль, читает launch data и сохраняет `VkAppSession`.
- `VkAppSessionStore` - временное хранилище текущей VK-сессии.

SDK не регистрирует пользователя на вашем backend и не отправляет игровые результаты.
Такая логика зависит от конкретного проекта: схемы пользователей, правил начисления очков,
количества попыток и формата API.

## Где работает

- В Unity Editor используется mock-режим.
- В WebGL билде SDK вызывает настоящий `window.vkBridge`.

## Подробно

- [Примеры использования](usage-flow.md)
