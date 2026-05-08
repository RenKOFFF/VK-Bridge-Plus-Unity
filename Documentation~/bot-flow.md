# Запуск из чат-бота

Unity не должен читать данные бота напрямую.

Рабочая схема:

1. Пользователь пишет в VK-бота.
2. Backend создает launch-сессию.
3. Бот отправляет кнопку `open_app` с `hash`.
4. Пользователь открывает mini app.
5. SDK читает launch params, `hash` и `sign`.
6. Игра отправляет эти данные на backend.
7. Backend проверяет `sign` и возвращает данные для игры.

В Unity WebGL билд нельзя класть:

- VK app secret;
- community token;
- bot token.

Эти данные должны жить только на backend.
