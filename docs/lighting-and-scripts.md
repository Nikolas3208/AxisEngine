# Скрипты, материалы и освещение

## Быстрый запуск

Нужны .NET 10 SDK и OpenGL 3.3 Core. Из корня репозитория выполните

```sh
dotnet build src/AxisEngine.slnx
dotnet run --project src/SundBox -- --lighting
```

В [демосцене](../src/SundBox/LightingDemo.cs) три сферы и три источника света. Скрипт [OrbitLight](../src/SundBox/OrbitLight.cs) перемещает тёплый точечный источник. Все меши и шейдеры создаются в памяти. Без флага `--lighting` приложение выбирает старый пример, если в рабочем каталоге есть папка `Assets`.

## Скрипты сущностей

Скрипт — отдельный класс C#, который наследует `EntityScript` и компилируется вместе с приложением. Пример для метода загрузки в наследнике `Application`

```csharp
var entity = World.CreateEntity();
entity.Add(new PointLight { Range = 4 });
var orbit = entity.Attach(new OrbitLight());
```

- Для каждой привязки создайте новый экземпляр скрипта. Одна сущность поддерживает несколько скриптов и один компонент каждого зарегистрированного типа.
- Перед первым активным обновлением движок вызывает `OnStart()`, затем на каждом шаге вызывает `OnUpdate(float deltaTime)`. Время передаётся в секундах.
- `orbit.Enabled = false` приостанавливает обновления. При повторном включении `OnStart` не вызывается.
- `entity.Detach(orbit)`, `World.Destroy(entity)` и освобождение мира вызывают `OnDestroy()` один раз на привязку. Скрипт может отключить или удалить себя внутри обработчика.
- Вне `Application` вызывайте `world.Update(deltaTime)` один раз за шаг и `LightSystem.Submit(world, renderer)` перед `renderer.Render()`.

## Параметры материала

```csharp
var material = Phong.CreateMaterial(resourceManager);
material.SetUniform("uAlbedo", new AxisEngine.Mathematics.Vector3(0.7f, 0.4f, 0.2f));
material.SetUniform("uShininess", 48f);
```

В файле `.material` рядом с полями `shaders`, `textures` и `dependences` можно добавить необязательный объект `uniforms`. Пример фрагмента файла

```json
{
  "uniforms": {
    "uAlbedo": { "type": "vec3", "value": { "X": 0.7, "Y": 0.4, "Z": 0.2 } },
    "uShininess": { "type": "float", "value": 48.0 }
  }
}
```

Поддерживаются `bool`, `int`, `float`, `vec2`, `vec3`, `vec4`. Сначала укажите `type`, затем `value`. Значения применяются после активации шейдера выбранного прохода. Имена чувствительны к регистру. Неактивные параметры игнорируются. `RemoveUniform` прекращает передачу значения, но уже записанное в программу OpenGL значение сохраняется до следующей записи.

## Освещение по Фонгу

Вершины содержат позицию и нормаль в атрибутах 0 и 1. Укажите `Model` и `ViewProjection` в `MeshRenderCommand` как `System.Numerics.Matrix4x4`. По умолчанию обе матрицы единичные. Укажите позицию камеры в мировых координатах через `uViewPosition`. Материал также принимает `uAlbedo`, `uAmbient`, `uSpecular` и `uShininess`.

- `DirectionLight.Direction` задаёт направление распространения света.
- `PointLight.Position` задаёт мировые координаты, `Range` — радиус затухания.
- `SpotLight` дополнительно использует `Direction`, `InnerAngleDegrees` и `OuterAngleDegrees`. Углы отсчитываются от оси конуса.

Система обрабатывает первые 16 активных источников с положительной интенсивностью. Цвет и глубина записываются в отдельный framebuffer (RGBA8 и Depth24), затем цвет копируется в предыдущую цель. Размер определяется текущим viewport. При использовании собственного OpenGL-рендерера вызовите `OpenGLBackendFactory.RegisterRenderSystems(renderer)` один раз.

## Проверки

```sh
dotnet run --project src/AxisEngine.Tests
dotnet run --project src/AxisEngine.Tests -- --gl
```

Первая команда проверяет жизненный цикл скриптов и передачу параметров материала после сериализации. Вторая дополнительно создаёт скрытое окно OpenGL, читает пиксели и проверяет источники света, блики, изменение размера и очистку состояния. При ошибке процесс завершается с ненулевым кодом.
