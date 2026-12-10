# WebGL template

SDK вызывает VK Bridge из JavaScript. Для этого на странице WebGL билда должен быть загружен VK Bridge:

```html
<script
  src="https://unpkg.com/@vkontakte/vk-bridge@3.0.2/dist/browser.min.js"
  integrity="sha256-gnum9FfNnnNRm1iyxmVkyvE4ZFIC8bujfcoLVn9gG7Q="
  crossorigin="anonymous"></script>
```

Если этого скрипта нет, `VkBridge.InitializeAsync()` не сможет вызвать `VKWebAppInit`.

## Автоматическая установка

В Unity откройте меню:

```text
Tools/VK Bridge + Unity/Install WebGL Template
```

Команда скопирует шаблон в проект:

```text
Assets/WebGLTemplates/VKBridgeUnity
```

После этого выберите шаблон:

```text
Project Settings/Player/WebGL/Resolution and Presentation/WebGL Template/VKBridgeUnity
```

## Ручная установка

Скопируйте папку:

```text
Packages/com.renkoff.vkbridge-unity/WebGLTemplates~/VKBridgeUnity
```

в:

```text
Assets/WebGLTemplates/VKBridgeUnity
```

Потом выберите `VKBridgeUnity` в настройках WebGL template.

## Обновление с 0.1.1

- **Готовый шаблон:** обновление UPM-пакета не меняет копию в `Assets/WebGLTemplates/VKBridgeUnity`. Сохраните свои правки и заново установите шаблон либо перенесите изменения вручную.
- **Свой шаблон:** после загрузки VK Bridge, но до подключения Unity Loader, вызовите `VKWebAppInit` и сохраните промис в `window.VKBridgeUnityInitPromise`. При ошибке очистите его, как в [шаблоне v0.2.0](https://github.com/RenKOFFF/VK-Bridge-Plus-Unity/blob/v0.2.0/WebGLTemplates~/VKBridgeUnity/index.html#L34-L54).

Оставьте вызов `VkBridge.InitializeAsync()` в C#: SDK использует промис ранней инициализации, а если его нет, отправляет `VKWebAppInit` сам. Ранний вызов не ускоряет скачивание файлов Unity.

## Когда это нужно

Шаблон нужен только для WebGL билда. В Unity Editor SDK работает через mock-режим и настоящий VK Bridge не вызывает.
