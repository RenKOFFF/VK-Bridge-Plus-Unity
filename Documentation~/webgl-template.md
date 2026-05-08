# WebGL template

SDK вызывает VK Bridge из JavaScript. Для этого на странице WebGL билда должен быть загружен VK Bridge:

```html
<script src="https://unpkg.com/@vkontakte/vk-bridge/dist/browser.min.js"></script>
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

## Когда это нужно

Шаблон нужен только для WebGL билда. В Unity Editor SDK работает через mock-режим и настоящий VK Bridge не вызывает.
