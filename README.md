
# Orders Workshop (Cursor Demo Project)

Мини‑CRM «Orders Management» для воркшопа по Cursor: .NET + MongoDB + React.
Проект укладывается в демонстрационный сценарий: Planning Mode → @files → Composer → Inline → PR Review.

## Структура
```
/backend
  /Domain/Order.cs
  /Application/Queries/GetReadyToShipOrdersQuery.cs
  /Application/DTOs/OrderDto.cs
  /Infrastructure/Mongo/MongoOrderRepository.cs
  /Infrastructure/Mongo/Indexes.cs
  /API/Controllers/OrdersController.cs
  /Orders.Workshop.csproj
  /Program.cs
  /appsettings.json
  /Tests/ApplicationTests/GetReadyToShipOrdersTests.cs

/frontend
  /src/api/orders.ts
  /src/components/OrdersTable.tsx
  /src/pages/orders/index.tsx
  /index.html
  /package.json
  /tsconfig.json
  /vite.config.ts

/.cursor/rules/backend.md
/.cursor/rules/frontend.md
/specs/ready-to-ship.md
```

## Быстрый старт (локальная разработка)

### Backend
1. Установите .NET 8 SDK.
2. Перейдите в папку `backend` и выполните:
   ```bash
   dotnet restore
   dotnet run
   ```
   По умолчанию API поднимется на `http://localhost:5179` (см. `appsettings.json`).

> В этой заготовке репозиторий Mongo реализован как **InMemory** версия для простоты запуска.
> Вы можете позже переключить его на реальный MongoDB, добавив строку подключения и коллекцию.

### Frontend
1. Установите Node.js (18+).
2. В папке `frontend`:
   ```bash
   npm install
   npm run dev
   ```
3. Откройте `http://localhost:5173`.

## Что показывать на воркшопе
- **Planning Mode** для задачи: «Показать ReadyToShip за последние 24 часа».
- **Composer**: создание Query + Handler + Endpoint + UI‑фильтр + тесты.
- **Inline (Tab)**: точечные правки сигнатур/индексов.
- **PR Review**: подключить AI‑ревью (Bugbot) и обсудить замечания.

## Демо‑эндпоинт
- `GET /orders/ready-to-ship?hours=24` — возвращает заказы со статусом `ReadyToShip` за последние `hours`. Работает на InMemory данных.

## Замена InMemory на Mongo
- Реализуйте в `MongoOrderRepository` подключение к MongoDB.Driver.
- Пропишите строку подключения и имя базы в `appsettings.json`.
- Включите инициализацию индексов в `Indexes.cs`.
