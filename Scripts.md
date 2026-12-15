# Скрипты ConnectWorks

Имена перед переименованием и актуальные пути. Клик по имени открывает исходный файл. В скобках указано имя в первой версии проекта, если оно отличалось.

## Персонаж

| Сейчас | Раньше | Назначение |
|---|---|---|
| [PlayerMovementController.cs](<Assets/Game/Player/Scripts/PlayerMovementController.cs>) | WindRunnerMovement | Движение, прыжок и поворот камеры |

## Ввод

| Сейчас | Раньше | Назначение |
|---|---|---|
| [GameplayInputController.cs](<Assets/Game/Settings/Input/GameplayInputController.cs>) | GameplayInput | Управление окнами, атакой, взаимодействием и быстрыми слотами |

## Интерфейс и звук

| Сейчас | Раньше | Назначение |
|---|---|---|
| [AudioSettingsController.cs](<Assets/Game/Interface/Scripts/AudioSettingsController.cs>) | SoundManager (VolumeController) | Фоновая музыка, звуки леса и настройки чувствительности |
| [GameOverController.cs](<Assets/Game/Interface/Scripts/GameOverController.cs>) | GameOverManager | Экран поражения и перезапуск уровня |
| [HotbarController.cs](<Assets/Game/Interface/Scripts/HotbarController.cs>) | ItemSlot | Выбор быстрого слота на HUD |
| [LegacyCurrencyHud.cs](<Assets/Game/Interface/Scripts/LegacyCurrencyHud.cs>) | NewMonoBehaviourScript (Value) | Старая версия счётчиков валют, отключена в сцене |
| [PlayerVitalsHud.cs](<Assets/Game/Interface/Scripts/PlayerVitalsHud.cs>) | Soundness (HP) | Здоровье, броня и жизни игрока |
| [QuitGameButton.cs](<Assets/Game/Interface/Scripts/QuitGameButton.cs>) | ExitGame (Exit) | Выход из игры |
| [SceneLoader.cs](<Assets/Game/Interface/Scripts/SceneLoader.cs>) | SceneLoader (play) | Переход между сценами |

## Бой

| Сейчас | Раньше | Назначение |
|---|---|---|
| [AttackHitbox.cs](<Assets/Game/Gameplay/Combat/Scripts/AttackHitbox.cs>) | Hitbox | Зона попадания и обработка контактов |
| [CombatUnit.cs](<Assets/Game/Gameplay/Combat/Scripts/CombatUnit.cs>) | Unit | Характеристики, атака и урон боевого персонажа |

## Взаимодействие

| Сейчас | Раньше | Назначение |
|---|---|---|
| [CookieCounterView.cs](<Assets/Game/Gameplay/Interaction/Scripts/Cookies/CookieCounterView.cs>) | CookieCounter | Отображение количества собранного печенья |
| [CookiePickup.cs](<Assets/Game/Gameplay/Interaction/Scripts/Cookies/CookiePickup.cs>) | Cookie | Подбор печенья |
| [IInteractable.cs](<Assets/Game/Gameplay/Interaction/Scripts/IInteractable.cs>) | IInteractable | Интерфейс объектов для взаимодействия |
| [InteractableLever.cs](<Assets/Game/Gameplay/Interaction/Scripts/InteractableLever.cs>) | Lever | Переключение рычага |

## Инвентарь

| Сейчас | Раньше | Назначение |
|---|---|---|
| [IInventory.cs](<Assets/Game/Gameplay/Inventory/Scripts/IInventory.cs>) | IInventory | Операции с инвентарём |
| [IInventoryItemDefinition.cs](<Assets/Game/Gameplay/Inventory/Scripts/IInventoryItemDefinition.cs>) | IItemDefinition | Интерфейс описания предмета в инвентаре |
| [IInventorySlot.cs](<Assets/Game/Gameplay/Inventory/Scripts/IInventorySlot.cs>) | IInventorySlot | Данные одного слота |
| [InventoryInitializer.cs](<Assets/Game/Gameplay/Inventory/Scripts/InventoryInitializer.cs>) | InventoryBootstrap | Создание инвентаря и подключение окна |
| [InventoryItemDefinition.cs](<Assets/Game/Gameplay/Inventory/Scripts/InventoryItemDefinition.cs>) | SOData_ItemDefinition | Данные предмета инвентаря в ScriptableObject |
| [InventoryModel.cs](<Assets/Game/Gameplay/Inventory/Scripts/InventoryModel.cs>) | Inventory | Хранение предметов и перенос между слотами |
| [InventorySlot.cs](<Assets/Game/Gameplay/Inventory/Scripts/InventorySlot.cs>) | InventorySlot | Содержимое одного слота |
| [InventorySlotView.cs](<Assets/Game/Gameplay/Inventory/Scripts/InventorySlotView.cs>) | UI_InventorySlot | Отображение и обработка действий с ячейкой рюкзака |
| [InventoryWindow.cs](<Assets/Game/Gameplay/Inventory/Scripts/InventoryWindow.cs>) | InventoryView | Окно рюкзака, страницы и перетаскивание |

## Магазин

| Сейчас | Раньше | Назначение |
|---|---|---|
| [DemoPurchaseGateway.cs](<Assets/Game/Gameplay/Shop/Scripts/DemoPurchaseGateway.cs>) | DemoPurchaseGateway | Тестовый баланс и обработка покупок в магазине |
| [IPurchaseGateway.cs](<Assets/Game/Gameplay/Shop/Scripts/IPurchaseGateway.cs>) | IPurchaseGateway | Интерфейс обработки покупок |
| [ShopCatalog.cs](<Assets/Game/Gameplay/Shop/Scripts/ShopCatalog.cs>) | ShopCatalog | Каталог товаров |
| [ShopController.cs](<Assets/Game/Gameplay/Shop/Scripts/ShopController.cs>) | ShopFacade | Открытие магазина и обработка запросов из окна |
| [ShopItemCardView.cs](<Assets/Game/Gameplay/Shop/Scripts/ShopItemCardView.cs>) | ShopItemView | Карточка товара и кнопка покупки |
| [ShopItemDefinition.cs](<Assets/Game/Gameplay/Shop/Scripts/ShopItemDefinition.cs>) | ShopItemDefinition | Данные товара и его цена |
| [ShopPurchaseService.cs](<Assets/Game/Gameplay/Shop/Scripts/ShopPurchaseService.cs>) | ShopService | Передача заказа обработчику покупки |
| [ShopWindow.cs](<Assets/Game/Gameplay/Shop/Scripts/ShopWindow.cs>) | ShopWindow | Окно магазина и список товаров |

## Кошелёк

| Сейчас | Раньше | Назначение |
|---|---|---|
| [CurrencyBalance.cs](<Assets/Game/Gameplay/Wallet/Scripts/Core/CurrencyBalance.cs>) | CurrencyModel | Баланс одной валюты |
| [CurrencyBalanceView.cs](<Assets/Game/Gameplay/Wallet/Scripts/CurrencyBalanceView.cs>) | CurrencyView | Отображение баланса одной валюты |
| [CurrencyType.cs](<Assets/Game/Gameplay/Wallet/Scripts/Core/CurrencyType.cs>) | TypeCurrency | Виды валют |
| [PlayerWallet.cs](<Assets/Game/Gameplay/Wallet/Scripts/PlayerWallet.cs>) | WalletManager | Кошелёк игрока и сохранение балансов |
| [WalletService.cs](<Assets/Game/Gameplay/Wallet/Scripts/WalletService.cs>) | S_SpendingCurrency | Доступ к операциям кошелька из других скриптов |

## Окружение

| Сейчас | Раньше | Назначение |
|---|---|---|
| [WaterReflection.cs](<Assets/Assets/Environment/IgniteCoders/Simple Water Shader/Resources/WaterReflection.cs>) | WaterReflection | Отражения воды из стороннего набора |
