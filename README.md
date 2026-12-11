# HW2

API для товаров на C# и .NET 10. Есть добавление товара, поиск по Id и список с фильтрами. Работает через HTTP и gRPC.

Данные хранятся в памяти, после перезапуска пропадают.

## Как запустить

Нужен .NET 10 SDK. В папке проекта:

```powershell
dotnet run --project Products.Api
```

Swagger: http://localhost:5080/swagger

gRPC: http://localhost:5081

Клиент запускается в отдельном терминале:

```powershell
dotnet run --project Products.Client
```

Он добавляет товар и выводит результат запросов.

## Запросы

- `POST /api/products` — добавить товар
- `GET /api/products/{id}` — найти по Id
- `GET /api/products` — получить список

Пример товара:

```json
{
  "name": "Чай",
  "price": 149.90,
  "weight": 0.1,
  "type": "Food",
  "warehouseNumber": 1
}
```

Фильтры списка: `createdOn` (дата в формате `yyyy-MM-dd`, UTC), `type`, `warehouseNumber`. Для страниц — `page` и `pageSize`.

Пример: `/api/products?type=Food&page=1&pageSize=5`.

Методы gRPC: `Create`, `Get`, `List`. Файл с описанием — `Products.Api/Protos/products.proto`.
