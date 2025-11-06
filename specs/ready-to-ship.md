
# Spec: ReadyToShip Orders

**User Story**
Как менеджер склада, я хочу видеть заказы ReadyToShip за последние 24 часа, чтобы быстро формировать отгрузки.

**Acceptance Criteria**
- Backend: endpoint `GET /orders/ready-to-ship?hours=24`.
- Фильтрация: `Status=ReadyToShip` и `UpdatedAt >= now - hours`.
- DTO: `OrderDto { id, number, status, updatedAt, customer }`.
- Frontend: чекбокс "Ready to ship" + колонка `Age (h)` в таблице заказов.
- Тесты: 2 юнит‑теста для Handler, 1 тест для OrdersTable.

**Constraints**
- Не ломать существующие контракты.
- Асинхронность, `CancellationToken`.
- Минимальные изменения UI.
