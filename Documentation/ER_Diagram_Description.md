# ER-диаграмма базы данных "Система продажи столовых приборов"

## Описание

Данный документ описывает структуру базы данных для системы продажи столовых приборов. База данных спроектирована в соответствии с третьей нормальной формой (3NF) и обеспечивает ссылочную целостность.

## Таблицы и их связи

### 1. Users (Пользователи)
**Назначение:** Хранение информации о пользователях системы и их ролях

**Атрибуты:**
- `UserId` (INT, PK) - Уникальный идентификатор пользователя
- `Login` (NVARCHAR(50), UNIQUE, NOT NULL) - Логин для входа в систему
- `Password` (NVARCHAR(255), NOT NULL) - Пароль пользователя
- `FirstName` (NVARCHAR(50), NOT NULL) - Имя пользователя
- `LastName` (NVARCHAR(50), NOT NULL) - Фамилия пользователя
- `MiddleName` (NVARCHAR(50)) - Отчество пользователя
- `Role` (NVARCHAR(20), NOT NULL) - Роль пользователя (Guest, Client, Manager, Admin)

**Связи:**
- Один ко многим с таблицей Orders (один пользователь может иметь много заказов)

### 2. Categories (Категории)
**Назначение:** Хранение категорий товаров

**Атрибуты:**
- `CategoryId` (INT, PK) - Уникальный идентификатор категории
- `CategoryName` (NVARCHAR(100), UNIQUE, NOT NULL) - Название категории
- `Description` (NVARCHAR(500)) - Описание категории

**Связи:**
- Один ко многим с таблицей Products (одна категория может содержать много товаров)

### 3. Manufacturers (Производители)
**Назначение:** Хранение информации о производителях товаров

**Атрибуты:**
- `ManufacturerId` (INT, PK) - Уникальный идентификатор производителя
- `ManufacturerName` (NVARCHAR(100), UNIQUE, NOT NULL) - Название производителя
- `Country` (NVARCHAR(50)) - Страна производителя
- `ContactInfo` (NVARCHAR(200)) - Контактная информация

**Связи:**
- Один ко многим с таблицей Products (один производитель может производить много товаров)

### 4. Products (Товары)
**Назначение:** Хранение информации о товарах

**Атрибуты:**
- `ProductId` (INT, PK) - Уникальный идентификатор товара
- `ProductName` (NVARCHAR(200), NOT NULL) - Наименование товара
- `Description` (NVARCHAR(1000)) - Описание товара
- `CategoryId` (INT, FK, NOT NULL) - Идентификатор категории
- `ManufacturerId` (INT, FK, NOT NULL) - Идентификатор производителя
- `Price` (DECIMAL(10,2), NOT NULL) - Цена товара
- `Unit` (NVARCHAR(20), NOT NULL) - Единица измерения
- `StockQuantity` (INT, NOT NULL) - Количество на складе
- `Discount` (DECIMAL(5,2), NOT NULL) - Скидка в процентах
- `ImagePath` (NVARCHAR(500)) - Путь к изображению товара
- `CreatedDate` (DATETIME) - Дата создания записи
- `UpdatedDate` (DATETIME) - Дата обновления записи

**Связи:**
- Многие к одному с таблицей Categories (товар относится к одной категории)
- Многие к одному с таблицей Manufacturers (товар производится одним производителем)
- Один ко многим с таблицей OrderItems (один товар может быть во многих заказах)

**Ограничения:**
- Price >= 0 (цена не может быть отрицательной)
- StockQuantity >= 0 (количество не может быть отрицательным)
- 0 <= Discount <= 100 (скидка от 0 до 100%)

### 5. Orders (Заказы)
**Назначение:** Хранение информации о заказах

**Атрибуты:**
- `OrderId` (INT, PK) - Уникальный идентификатор заказа
- `Article` (NVARCHAR(50), UNIQUE, NOT NULL) - Артикул заказа
- `OrderDate` (DATETIME, NOT NULL) - Дата заказа
- `DeliveryDate` (DATETIME) - Дата выдачи
- `Status` (NVARCHAR(50), NOT NULL) - Статус заказа (New, Processing, Shipped, Delivered, Cancelled)
- `DeliveryPoint` (NVARCHAR(200)) - Адрес пункта выдачи
- `UserId` (INT, FK) - Идентификатор пользователя

**Связи:**
- Многие к одному с таблицей Users (заказ принадлежит одному пользователю)
- Один ко многим с таблицей OrderItems (один заказ может содержать много товаров)

### 6. OrderItems (Элементы заказа)
**Назначение:** Хранение информации о товарах в заказе

**Атрибуты:**
- `OrderItemId` (INT, PK) - Уникальный идентификатор элемента заказа
- `OrderId` (INT, FK, NOT NULL) - Идентификатор заказа
- `ProductId` (INT, FK, NOT NULL) - Идентификатор товара
- `Quantity` (INT, NOT NULL) - Количество товара
- `PriceAtOrder` (DECIMAL(10,2), NOT NULL) - Цена товара на момент заказа

**Связи:**
- Многие к одному с таблицей Orders (элемент принадлежит одному заказу)
- Многие к одному с таблицей Products (элемент ссылается на один товар)

**Ограничения:**
- Quantity > 0 (количество должно быть положительным)
- PriceAtOrder >= 0 (цена не может быть отрицательной)

## Схема связей

```
Users (1) ----< (0..*) Orders
                |
                | (1)
                |
                v
          OrderItems (0..*) >---- (1) Products
                                     |
                                     | (1)
                                     v
                               Categories (1) ----< (0..*) Products
                               Manufacturers (1) ----< (0..*) Products
```

## Ссылочная целостность

### Внешние ключи (Foreign Keys):

1. **Products.CategoryId** → **Categories.CategoryId**
   - ON DELETE NO ACTION (нельзя удалить категорию, если есть товары)
   - ON UPDATE CASCADE

2. **Products.ManufacturerId** → **Manufacturers.ManufacturerId**
   - ON DELETE NO ACTION (нельзя удалить производителя, если есть товары)
   - ON UPDATE CASCADE

3. **Orders.UserId** → **Users.UserId**
   - ON DELETE SET NULL (при удалении пользователя поле UserId становится NULL)
   - ON UPDATE CASCADE

4. **OrderItems.OrderId** → **Orders.OrderId**
   - ON DELETE CASCADE (при удалении заказа удаляются все элементы заказа)
   - ON UPDATE CASCADE

5. **OrderItems.ProductId** → **Products.ProductId**
   - ON DELETE NO ACTION (нельзя удалить товар, если он есть в заказах)
   - ON UPDATE CASCADE

## Индексы

Для оптимизации производительности созданы следующие индексы:

- **IX_Products_CategoryId** на Products(CategoryId)
- **IX_Products_ManufacturerId** на Products(ManufacturerId)
- **IX_Products_StockQuantity** на Products(StockQuantity)
- **IX_Orders_UserId** на Orders(UserId)
- **IX_Orders_Status** на Orders(Status)
- **IX_Orders_OrderDate** на Orders(OrderDate)
- **IX_OrderItems_OrderId** на OrderItems(OrderId)
- **IX_OrderItems_ProductId** на OrderItems(ProductId)

## Нормализация

База данных соответствует третьей нормальной форме (3NF):

1. **Первая нормальная форма (1NF):** Все атрибуты атомарны, нет повторяющихся групп
2. **Вторая нормальная форма (2NF):** Все неключевые атрибуты полностью зависят от первичного ключа
3. **Третья нормальная форма (3NF):** Нет транзитивных зависимостей неключевых атрибутов от первичного ключа

## Примечания

- Все идентификаторы (PK) являются автоинкрементными
- Строковые поля используют тип NVARCHAR для поддержки Unicode
- Денежные значения хранятся в DECIMAL для точности
- Даты и время хранятся в DATETIME
- База данных поддерживает каскадные обновления для поддержания целостности данных
