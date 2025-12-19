# Инструкция по использованию API

## Общая информация

Это REST API для управления аптеками и лекарствами, построенное на ASP.NET Core. API использует JWT-аутентификацию и ограничение скорости запросов.

**Базовый URL:** `http://localhost:5000`

**Swagger UI:** В режиме разработки доступен по адресу `http://localhost:5000/swagger`

---

## Аутентификация

Большинство эндпоинтов требуют JWT-токен для доступа. Исключение составляют:
- `GET /` - тестовый эндпоинт
- `POST /login` - получение токена
- `GET /test` - тестовая статистика

### Получение токена

**Эндпоинт:** `POST /login`

**Заголовки:**
```
Content-Type: application/json
```

**Тело запроса:**
```json
{
  "login": "ваш_логин",
  "password": "ваш_пароль"
}
```

**Пример запроса (cURL):**
```bash
curl -X POST http://localhost:5000/login \
  -H "Content-Type: application/json" \
  -d "{\"login\":\"admin\",\"password\":\"password123\"}"
```

**Пример ответа:**
```json
{
  "access_token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin"
}
```

**Важно:**
- Токен действителен в течение **5 минут**
- После истечения срока действия необходимо получить новый токен

### Использование токена

После получения токена, добавляйте его в заголовок всех защищенных запросов:

```
Authorization: Bearer <ваш_токен>
```

---

## Ограничение скорости запросов

API использует ограничение скорости: **1 запрос в 15 секунд** на эндпоинт.

При превышении лимита вы получите ошибку `429 Too Many Requests`.

---

## Эндпоинты API

### 1. Лекарства (Medicines)

Базовый путь: `/api/medicines`

Все эндпоинты требуют аутентификации.

#### Получить все лекарства

**Эндпоинт:** `GET /api/medicines`

**Заголовки:**
```
Authorization: Bearer <токен>
```

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/api/medicines \
  -H "Authorization: Bearer <ваш_токен>"
```

**Пример ответа:**
```json
[
  {
    "medicineId": 1,
    "medicineCode": 101,
    "medicineName": "Аспирин",
    "manufactureDate": "2023-01-15T00:00:00",
    "expirationDate": "2025-01-15T00:00:00",
    "packageCount": 10,
    "pharmacyNumber": 1,
    "cost": 1505.00
  }
]
```

#### Получить лекарство по ID

**Эндпоинт:** `GET /api/medicines/{id}`

**Параметры:**
- `id` (long) - идентификатор лекарства

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/api/medicines/1 \
  -H "Authorization: Bearer <ваш_токен>"
```

**Пример ответа:**
```json
{
  "medicineId": 1,
  "medicineCode": 101,
  "medicineName": "Аспирин",
  "manufactureDate": "2023-01-15T00:00:00",
  "expirationDate": "2025-01-15T00:00:00",
  "packageCount": 10,
  "pharmacyNumber": 1,
  "cost": 1505.00
}
```

**Коды ответа:**
- `200 OK` - лекарство найдено
- `404 Not Found` - лекарство не найдено

#### Создать новое лекарство

**Эндпоинт:** `POST /api/medicines`

**Заголовки:**
```
Authorization: Bearer <токен>
Content-Type: application/json
```

**Тело запроса:**
```json
{
  "medicineCode": 108,
  "medicineName": "Новое лекарство",
  "manufactureDate": "2024-01-01T00:00:00",
  "expirationDate": "2026-01-01T00:00:00",
  "packageCount": 20,
  "pharmacyNumber": 1,
  "cost": 2000.00
}
```

**Пример запроса:**
```bash
curl -X POST http://localhost:5000/api/medicines \
  -H "Authorization: Bearer <ваш_токен>" \
  -H "Content-Type: application/json" \
  -d "{\"medicineCode\":108,\"medicineName\":\"Новое лекарство\",\"manufactureDate\":\"2024-01-01T00:00:00\",\"expirationDate\":\"2026-01-01T00:00:00\",\"packageCount\":20,\"pharmacyNumber\":1,\"cost\":2000.00}"
```

**Пример ответа:**
```json
{
  "medicineId": 16,
  "medicineCode": 108,
  "medicineName": "Новое лекарство",
  "manufactureDate": "2024-01-01T00:00:00",
  "expirationDate": "2026-01-01T00:00:00",
  "packageCount": 20,
  "pharmacyNumber": 1,
  "cost": 2000.00
}
```

#### Обновить лекарство

**Эндпоинт:** `PUT /api/medicines`

**Заголовки:**
```
Authorization: Bearer <токен>
Content-Type: application/json
```

**Тело запроса:**
```json
{
  "medicineId": 1,
  "medicineCode": 101,
  "medicineName": "Аспирин обновленный",
  "manufactureDate": "2023-01-15T00:00:00",
  "expirationDate": "2025-01-15T00:00:00",
  "packageCount": 15,
  "pharmacyNumber": 1,
  "cost": 2000.00
}
```

**Пример запроса:**
```bash
curl -X PUT http://localhost:5000/api/medicines \
  -H "Authorization: Bearer <ваш_токен>" \
  -H "Content-Type: application/json" \
  -d "{\"medicineId\":1,\"medicineCode\":101,\"medicineName\":\"Аспирин обновленный\",\"manufactureDate\":\"2023-01-15T00:00:00\",\"expirationDate\":\"2025-01-15T00:00:00\",\"packageCount\":15,\"pharmacyNumber\":1,\"cost\":2000.00}"
```

**Коды ответа:**
- `200 OK` - лекарство обновлено
- `404 Not Found` - лекарство не найдено

#### Удалить лекарство

**Эндпоинт:** `DELETE /api/medicines/{id}`

**Параметры:**
- `id` (long) - идентификатор лекарства

**Пример запроса:**
```bash
curl -X DELETE http://localhost:5000/api/medicines/1 \
  -H "Authorization: Bearer <ваш_токен>"
```

**Коды ответа:**
- `200 OK` - лекарство удалено
- `404 Not Found` - лекарство не найдено

#### Удалить лекарства с истекшим сроком годности

**Эндпоинт:** `DELETE /api/medicines/expired`

**Пример запроса:**
```bash
curl -X DELETE http://localhost:5000/api/medicines/expired \
  -H "Authorization: Bearer <ваш_токен>"
```

**Пример ответа:**
```json
{
  "message": "Удалено лекарств с истекшим сроком годности: 3",
  "deletedCount": 3,
  "deletedMedicines": [
    {
      "medicineId": 8,
      "medicineName": "Аспирин",
      "expirationDate": "2024-10-15T00:00:00"
    }
  ]
}
```

---

### 2. Аптеки (Pharmacies)

Базовый путь: `/api/pharmacies`

Все эндпоинты требуют аутентификации.

#### Получить все аптеки

**Эндпоинт:** `GET /api/pharmacies`

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/api/pharmacies \
  -H "Authorization: Bearer <ваш_токен>"
```

**Пример ответа:**
```json
[
  {
    "pharmacyId": 1,
    "medicineCode": 101,
    "medicineName": "Аспирин",
    "pricePerUnit": 150.50
  }
]
```

#### Получить аптеку по ID

**Эндпоинт:** `GET /api/pharmacies/{id}`

**Параметры:**
- `id` (long) - идентификатор аптеки

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/api/pharmacies/1 \
  -H "Authorization: Bearer <ваш_токен>"
```

#### Получить аптеки с указанным лекарством

**Эндпоинт:** `GET /api/pharmacies/with-medicine/{medicineCode}`

**Параметры:**
- `medicineCode` (int) - код лекарства

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/api/pharmacies/with-medicine/101 \
  -H "Authorization: Bearer <ваш_токен>"
```

**Пример ответа:**
```json
[
  {
    "pharmacyId": 1,
    "medicineCode": 101,
    "medicineName": "Аспирин",
    "pricePerUnit": 150.50
  }
]
```

**Коды ответа:**
- `200 OK` - аптеки найдены
- `404 Not Found` - аптеки с указанным лекарством не найдены

#### Создать новую аптеку

**Эндпоинт:** `POST /api/pharmacies`

**Заголовки:**
```
Authorization: Bearer <токен>
Content-Type: application/json
```

**Тело запроса:**
```json
{
  "medicineCode": 108,
  "medicineName": "Новое лекарство",
  "pricePerUnit": 250.00
}
```

**Пример запроса:**
```bash
curl -X POST http://localhost:5000/api/pharmacies \
  -H "Authorization: Bearer <ваш_токен>" \
  -H "Content-Type: application/json" \
  -d "{\"medicineCode\":108,\"medicineName\":\"Новое лекарство\",\"pricePerUnit\":250.00}"
```

#### Обновить аптеку

**Эндпоинт:** `PUT /api/pharmacies`

**Заголовки:**
```
Authorization: Bearer <токен>
Content-Type: application/json
```

**Тело запроса:**
```json
{
  "pharmacyId": 1,
  "medicineCode": 101,
  "medicineName": "Аспирин обновленный",
  "pricePerUnit": 200.00
}
```

**Пример запроса:**
```bash
curl -X PUT http://localhost:5000/api/pharmacies \
  -H "Authorization: Bearer <ваш_токен>" \
  -H "Content-Type: application/json" \
  -d "{\"pharmacyId\":1,\"medicineCode\":101,\"medicineName\":\"Аспирин обновленный\",\"pricePerUnit\":200.00}"
```

#### Удалить аптеку

**Эндпоинт:** `DELETE /api/pharmacies/{id}`

**Параметры:**
- `id` (long) - идентификатор аптеки

**Пример запроса:**
```bash
curl -X DELETE http://localhost:5000/api/pharmacies/1 \
  -H "Authorization: Bearer <ваш_токен>"
```

---

### 3. Тестовые эндпоинты

#### Тестовая статистика

**Эндпоинт:** `GET /test`

**Описание:** Возвращает количество аптек и лекарств в базе данных. Не требует аутентификации.

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/test
```

**Пример ответа:**
```
There are 7 pharmacies
There are 15 medicines
```

#### Приветствие

**Эндпоинт:** `GET /`

**Описание:** Простой тестовый эндпоинт. Не требует аутентификации.

**Пример запроса:**
```bash
curl -X GET http://localhost:5000/
```

**Пример ответа:**
```
Hello World!
```

---

## Структура данных

### Medicine (Лекарство)

```json
{
  "medicineId": 0,           // long - уникальный идентификатор
  "medicineCode": 0,         // int - код лекарства
  "medicineName": "string",  // string - название лекарства (обязательное)
  "manufactureDate": "2024-01-01T00:00:00",  // DateTime - дата изготовления
  "expirationDate": "2026-01-01T00:00:00",   // DateTime - срок годности
  "packageCount": 0,         // int - количество упаковок
  "pharmacyNumber": 0,       // int - номер аптеки
  "cost": 0.00              // decimal(8,2) - стоимость лекарств
}
```

### Pharmacy (Аптека)

```json
{
  "pharmacyId": 0,           // long - уникальный идентификатор
  "medicineCode": 0,         // int - код лекарства (ключевое поле)
  "medicineName": "string",  // string - название лекарства (обязательное)
  "pricePerUnit": 0.00      // decimal(8,2) - цена за единицу
}
```

### MyUser (Пользователь)

```json
{
  "login": "string",         // string - логин (обязательное)
  "password": "string"      // string - пароль (обязательное)
}
```

---

## Примеры использования

### Полный цикл работы с API

#### 1. Получение токена

```bash
# Получаем токен
TOKEN=$(curl -s -X POST http://localhost:5000/login \
  -H "Content-Type: application/json" \
  -d '{"login":"admin","password":"password123"}' | jq -r '.access_token')

echo "Токен: $TOKEN"
```

#### 2. Получение всех лекарств

```bash
curl -X GET http://localhost:5000/api/medicines \
  -H "Authorization: Bearer $TOKEN"
```

#### 3. Создание нового лекарства

```bash
curl -X POST http://localhost:5000/api/medicines \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "medicineCode": 108,
    "medicineName": "Новое лекарство",
    "manufactureDate": "2024-01-01T00:00:00",
    "expirationDate": "2026-01-01T00:00:00",
    "packageCount": 20,
    "pharmacyNumber": 1,
    "cost": 2000.00
  }'
```

#### 4. Поиск аптек с определенным лекарством

```bash
curl -X GET http://localhost:5000/api/pharmacies/with-medicine/101 \
  -H "Authorization: Bearer $TOKEN"
```

#### 5. Удаление лекарств с истекшим сроком годности

```bash
curl -X DELETE http://localhost:5000/api/medicines/expired \
  -H "Authorization: Bearer $TOKEN"
```

---

## Коды ответов HTTP

- `200 OK` - запрос выполнен успешно
- `401 Unauthorized` - отсутствует или недействителен токен аутентификации
- `404 Not Found` - ресурс не найден
- `429 Too Many Requests` - превышен лимит запросов (1 запрос в 15 секунд)

---

## Примечания

1. **База данных:** API использует SQL Server LocalDB. База данных автоматически создается и заполняется тестовыми данными при первом запуске.

2. **Swagger UI:** В режиме разработки доступна интерактивная документация Swagger по адресу `http://localhost:5000/swagger`. Это удобный способ тестирования API.

3. **Ограничение скорости:** Ограничение в 1 запрос в 15 секунд применяется ко всем эндпоинтам. Учитывайте это при разработке клиентских приложений.

4. **Время жизни токена:** JWT-токен действителен 5 минут. После истечения срока необходимо получить новый токен.

5. **Формат дат:** API использует формат ISO 8601 для дат: `YYYY-MM-DDTHH:mm:ss`

---

## Запуск проекта

1. Убедитесь, что установлен .NET SDK (версия 8.0 или выше)
2. Установите SQL Server LocalDB (обычно устанавливается вместе с Visual Studio)
3. Запустите проект:
   ```bash
   cd Lab3
   dotnet run
   ```
4. API будет доступен по адресу `http://localhost:5000`

---

## Решение проблем

### Ошибка: "Не удалось найти доступный endpoint"

Эта ошибка возникает, когда клиентское приложение не может подключиться к API. Вот пошаговая инструкция по решению:

#### 1. Проверьте, запущен ли сервер

Убедитесь, что API сервер запущен:

```bash
cd Lab3
dotnet run
```

Вы должны увидеть сообщение типа:
```
Now listening on: http://localhost:5000
```

#### 2. Проверьте базовый URL в клиенте

Убедитесь, что в клиентском приложении указан правильный базовый URL:
- **Базовый URL:** `http://localhost:5000`
- **Для Swagger:** `http://localhost:5000/swagger`

#### 3. Проверьте правильность путей к эндпоинтам

Убедитесь, что вы используете правильные пути:

- ✅ `POST http://localhost:5000/login` - для аутентификации
- ✅ `GET http://localhost:5000/api/medicines` - для получения лекарств
- ✅ `GET http://localhost:5000/api/pharmacies` - для получения аптек
- ❌ `GET http://localhost:5000/medicines` - неправильно (отсутствует `/api`)
- ❌ `GET http://localhost:5000/api/medicine` - неправильно (неверное имя контроллера)

#### 4. Проверьте аутентификацию

Большинство эндпоинтов требуют JWT-токен. Убедитесь, что:

1. Вы сначала получаете токен через `POST /login`
2. Токен добавляется в заголовок `Authorization: Bearer <токен>`
3. Токен не истек (действителен 5 минут)

#### 5. Проверьте порт

По умолчанию API работает на порту **5000**. Если порт занят, .NET может использовать другой порт. Проверьте вывод консоли при запуске или файл `Properties/launchSettings.json`.

#### 6. Проверьте CORS (если клиент на другом порту/домене)

Если ваше клиентское приложение работает на другом порту (например, `http://localhost:3000` для React или `http://localhost:4200` для Angular), вам нужно настроить CORS в `Program.cs`:

```csharp
// Добавьте в builder.Services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Добавьте в app после builder.Build()
app.UseCors("AllowAll");
```

#### 7. Проверьте ограничение скорости

API ограничивает количество запросов: **1 запрос в 15 секунд**. Если вы делаете запросы слишком часто, вы получите ошибку `429 Too Many Requests`. Подождите 15 секунд между запросами.

#### 8. Тестирование через браузер или Swagger

Проверьте доступность API через браузер:

- `http://localhost:5000/` - должно вернуть "Hello World!"
- `http://localhost:5000/test` - должно показать статистику
- `http://localhost:5000/swagger` - должно открыть Swagger UI

#### 9. Проверьте логи сервера

При запуске сервера проверьте логи на наличие ошибок. Особенно обратите внимание на:
- Ошибки подключения к базе данных
- Ошибки миграции
- Ошибки запуска сервера

#### 10. Проверьте базу данных

Убедитесь, что SQL Server LocalDB установлен и работает:

```bash
sqllocaldb info MSSQLLocalDB
```

#### Пример диагностики проблемы

Если проблема сохраняется, выполните следующие шаги:

1. **Проверьте доступность сервера:**
   ```bash
   curl http://localhost:5000/
   ```
   Должно вернуть: `Hello World!`

2. **Проверьте тестовый эндпоинт:**
   ```bash
   curl http://localhost:5000/test
   ```
   Должно вернуть статистику по аптекам и лекарствам.

3. **Проверьте эндпоинт логина:**
   ```bash
   curl -X POST http://localhost:5000/login \
     -H "Content-Type: application/json" \
     -d "{\"login\":\"test\",\"password\":\"test\"}"
   ```
   Если пользователь существует, вернется токен. Если нет - `401 Unauthorized`.

---

## Дополнительная информация

Для получения более подробной информации об API в интерактивном режиме используйте Swagger UI, доступный в режиме разработки по адресу `http://localhost:5000/swagger`.

