# A Little Memory

3D-игра от первого лица в эстетике PSX: уютный зимний фэнтезийный хоррор.
Пиксельные текстуры, «дрожащие» вершины как на PlayStation 1, снегопад, дом в лесу — и миссии, которые ведут игрока по истории.

> Проект в стадии прототипа: одна сцена, но базовые системы (движение, интеракции, миссии, UI-текст) уже работают и связаны в единый цикл.

---

## Стек

| Что | Детали |
|---|---|
| Движок | Unity 6 (6000.0.72f1), URP (пресеты PC и Mobile в `Assets/Game/Settings`) |
| Язык | C#, игровой код в `Assets/Game/Scripts` |
| Твины | [DOTween](https://dotween.demigiant.com) (`Assets/Plugins/Demigiant`) |
| UI-текст | TextMeshPro + собственный движок анимации текста (см. [TextEngine](#textengine)) |

## Как запустить

1. Unity Hub → установить Unity **6000.0.72f1** (обязательно эту версию)
2. Открыть папку проекта, дождаться импорта
3. Открыть сцену `Assets/Game/Scenes/SampleScene.unity` → **▶ Play**

**Управление:** `WASD` — движение, мышь — камера, `Shift` — бег, `E` — взаимодействие с объектами.

---

## Архитектура

### Карта кода

```
Assets/Game/Scripts/
├── Utils/                      — ядро
│   ├── Bootstrap.cs            — точка входа: регистрирует сервисы, инициализирует миссии
│   ├── ServiceLocator.cs       — статический реестр сервисов + интерфейсы (IService, IMissionManager)
│   ├── TextTranslation.cs      — TextEngine: печать по буквам + анимация текста (namespace Common.Text)
│   ├── TextEngine.md           — документация TextEngine
│   └── SceneObjectAction.cs    — пример действия для SceneObject (SceneObjectActionSample)
├── Systems/
│   ├── Player/
│   │   ├── PlayerController.cs  — тонкая MonoBehaviour-обёртка; вся логика в PlayerMover (обычный класс)
│   │   ├── PlayerConfig.cs      — PlayerConfigWraper (SO-обёртка настроек игрока)
│   │   └── PlayerInteractor.cs  — рейкаст по нажатию E → ISceneObject.Interact()
│   ├── Objects/
│   │   ├── SceneObject.cs      — интерактивный объект + базовый класс ActionData
│   │   └── Classes/            — конкретные действия (Door, Mission)
│   ├── Mission/
│   │   ├── Mission.cs          — ScriptableObject миссии (id + MissionData)
│   │   └── MissionManager.cs   — последовательное прохождение, логика прогресса
│   └── UI/
│       └── GUIManager.cs       — текстовые поля UI, печать описаний с автозатуханием
└── (Configs — .asset-конфиги разложены рядом с системами:
     Objects/SimpleConfigs, Mission/Configs, Resources/PlayerConfig)
```

### Точка входа и сервисы

`Bootstrap.Awake()` — единственная точка старта:
`ServiceLocator.Clear()` → регистрирует `GUIManager` и `IMissionManager` → `mission.Init()`.

`ServiceLocator` — простой статический реестр (`Register<T>` / `GetService<T>`). Системы не ищут друг друга по сцене, а берут зависимости из реестра — новые сервисы регистрируются там же, в `Bootstrap`.

### Поток взаимодействия (главная «спица» проекта)

```
[PlayerInteractor]  — клавиша E, рейкаст 10 м
        ↓
[SceneObject]  — Interact() обходит массив ActionData
        ↓
ActionData (ScriptableObject, данные отдельно от логики)
        ├── SceneObjectDoor     → DOTween-поворот двери (открыто ⇄ закрыто)
        ├── SceneObjectMission  → IMissionManager.AddPointById(id)
        └── SceneObjectActionSample → GUIManager.SetDescription(text)
```

Двери и триггеры миссий — **не код, а конфиги**: один и тот же `SceneObject` меняет поведение просто заменой `.asset`-действий в инспекторе, без программирования.

### Миссии

- `Mission` (SO): `id` + `MissionData` (`count`, `maxCount`, `UnityEvent onCompleting`).
- `MissionManager`: держит список миссий, **порядок в списке = порядок прохождения**. Событие `onCompleting` двигает `currentMission` к следующей; уже пройденные пропускаются.
- Прогресс начисляют объекты сцены через `AddPointById` (см. поток выше). Настройки — `.asset` в `Assets/Game/Scripts/Systems/Mission/Configs`.

### Player

- `PlayerController` — обёртка; логика в обычном классе `PlayerMover` (удобно тестировать, нет привязки к MonoBehaviour).
- Движение: Rigidbody + `FixedUpdate`, мышь — `LateUpdate`, гравитация — рейкаст «на земле».
- Настройки (`speed`, `sensivity`, `runningSpeed`) — в `Assets/Resources/PlayerConfig.asset` (SO `PlayerConfigWraper`).

### TextEngine

Собственный текстовый движок (`Common.Text`, файл `TextTranslation.cs`): побуквенная печать + «дрёргание» кусков текста через вершины TMP.

```csharp
// «мир» печатается и дёргается, остальное — обычно
GUIManager.SetDescription("Привет<!>мир</!>!");
```

Полная документация с API, синтаксисом меток и списком известных багов: **`Assets/Game/Scripts/Utils/TextEngine.md`**.

---

## PSX-вайб (визуал)

- **`Assets/Game/Shaders/PSXSnow.shader`** — процедурная снежинка для URP-партиклов: снежинка рисуется без текстуры (жирное тело + 4 луча на пиксельной сетке), альфа упорядоченно дизерится (Bayer 4×4), вершины «прилипают» к виртуальной сетке 320×240 — классическое дрожание PSX. Далёкие хлопья плавно тают в ночи.
- Материал `Assets/Game/Materials/PSXSnow.mat`, префаб снегопада `Assets/Game/Prefabs/Snow.prefab`.
- Пиксельные текстуры — `Assets/Game/Textures/`, модель дома — `Assets/Game/Models/house.fbx`.

---

## Как расширять

**Новое действие для объекта** (пример: свет, звук, новый тип дверей):
1. Унаследоваться от `ActionData`, файл в `Systems/Objects/Classes`, меню создания: `[CreateAssetMenu(menuName = "Custom/Actions/...")]`
2. Создать `.asset`, повесить в `data` у нужного `SceneObject` в инспекторе

**Новая миссия:**
1. Создать `Mission` SO (рядом лежат конфиги в `Mission/Configs`)
2. Добавить его в `missionList` у `MissionManager` — на нужную позицию в порядке прохождения

**Новый сервис:**
1. Реализовать интерфейс / зарегистрировать экземпляр в `Bootstrap.Awake()`
2. Достаётся из любой системы через `ServiceLocator.GetService<T>()`

---

## Известные особенности

Честно о шероховатостях (каждую можно считать таской на будущее):

- Имена файлов не совпадают с именами классов: `SceneObjectAction.cs` содержит `SceneObjectActionSample`, `PlayerConfig.cs` — `PlayerConfigWraper`. Классы ищи по содержимому, а не по файлу.
- В `GUIManager` подписаны два поля (`0 — описание`, `1 — диалоги`), но используется пока только описание; диалоговая линия — в планах.
- Дока `TextEngine.md` местами опережает код (параметр `voice` описан, но в сигнатуре ещё не добавлен).
- Пустые заготовки-папки: `Scripts/Common`, `Scripts/Systems/Effects` — под будущие системы.
- Полный список подводных камней TextEngine — в самой доке (`TextEngine.md`, раздел «Известные особенности»).

## Структура репозитория

```
Assets/
├── Game/          — вся игра: Scenes, Scripts, Shaders, Materials, Textures, Models, Prefabs, Settings
├── Plugins/       — DOTween
└── Resources/     — PlayerConfig.asset
Packages/ ProjectSettings/   — стандарт Unity
```
