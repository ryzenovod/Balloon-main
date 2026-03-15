# VR Hot Air Balloon (Unity)

Ниже реализован базовый прототип воздушного шара для VR под требования:
- Unity `2022.3.62f3`
- OpenXR `1.14.3`
- XR Interaction Toolkit `3.1.2`

## Что сделано

Добавлены скрипты:
- `Assets/Scripts/VRBalloon/HotAчirBalloonController.cs`
  - Подъем шара за счет рычага тяги.
  - Три режима тяги:
    - Нижнее положение рычага (`-1`) — тяги вверх нет, шар опускается под действием гравитации.
    - Среднее положение (`0`) — режим удержания высоты (фиксирует текущую высоту и стабилизирует ее).
    - Верхнее положение (`+1`) — максимальная тяга вверх.
  - Поворот направления полета (yaw) отдельным управляющим сигналом.
  - Постоянный горизонтальный дрейф вперед по текущему направлению.

- `Assets/Scripts/VRBalloon/XRLeverNormalized.cs`
  - XR-рычаг на базе `XRGrabInteractable`.
  - Выдает нормализованное значение в диапазоне `[-1..1]`.
  - Можно использовать как для тяги, так и для управления поворотом.

- `Assets/Scripts/VRBalloon/BalloonPassengerBinder.cs`
  - Привязывает `XR Origin` к шару при входе в триггер корзины.
  - Отвязывает при выходе.
  - Нужен для стабильного перемещения игрока вместе с платформой шара.

## Настройка сцены (пошагово)

1. **Подготовка XR**
   - В `Project Settings > XR Plug-in Management` включить OpenXR.
   - Проверить версию OpenXR пакета `1.14.3`.
   - Убедиться, что установлен XR Interaction Toolkit `3.1.2`.

2. **Добавить XR Origin**
   - Создать префаб игрока из XR Interaction Toolkit (например, `XR Origin (VR)`).
   - Назначить объекту XR Origin тег `XROrigin`.

3. **Создать шар**
   - Корневой объект `BalloonRoot` с `Rigidbody`:
     - `Use Gravity` = On
     - `Mass` в диапазоне 100–300 (подберите под сцену)
     - `Drag` около 0.5–1.5
     - `Angular Drag` около 2–4
   - Добавить `HotAirBalloonController` на `BalloonRoot`.
   - В поле `Steering Pivot` указать `BalloonRoot` (или отдельный pivot).

4. **Сделать корзину-платформу**
   - У корзины должен быть `Collider` (не trigger), чтобы по ней можно было ходить.
   - Добавить дочерний объект-триггер внутри корзины (`Is Trigger = true`) и повесить на него `BalloonPassengerBinder`.

5. **Добавить рычаг тяги**
   - Создать объект-рычаг с `XRGrabInteractable`.
   - Добавить `XRLeverNormalized`.
   - В `On Value Changed` подключить `BalloonRoot/HotAirBalloonController.SetBurnerInput(float)`.
   - Диапазон углов рычага оставить по умолчанию `-45..45` или подправить под модель.

6. **Добавить рычаг направления**
   - Аналогично создать второй рычаг с `XRLeverNormalized`.
   - В `On Value Changed` подключить `BalloonRoot/HotAirBalloonController.SetSteeringInput(float)`.

7. **Телепортация внутрь/наружу шара**
   - На земле рядом с шаром разместить `Teleportation Anchor` (внешняя точка).
   - Внутри корзины разместить второй `Teleportation Anchor` (внутренняя точка).
   - Убедиться, что у XR Origin настроен `Teleportation Provider` и активен `Locomotion Mediator` согласно XRI 3.1.2.

## Рекомендованные параметры

Для `HotAirBalloonController`:
- `maxUpwardAcceleration`: `6..10`
- `altitudeHoldAcceleration`: `20..35`
- `altitudeHoldDamping`: `4..8`
- `forwardAcceleration`: `1.5..3`
- `steeringYawSpeed`: `25..60`

Если шар "плавает" слишком резко — уменьшайте `altitudeHoldAcceleration` и/или увеличивайте `altitudeHoldDamping`.

## Важно

Это прототип игровой механики. Для production-качества обычно дополнительно делают:
- ограничение по максимальной высоте;
- зоны ветра;
- VFX/звук горелки;
- сетевую синхронизацию (если multiplayer);
- более продвинутую систему движения игрока на движущихся платформах.
