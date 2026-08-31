# ConferenceRoomsApi
API для управления конференц-залами, бронированиями и расчёта стоимости аренды.
Стек: .NET 8, ASP.NET Core Web API, EF Core (SQL Server), Swagger, FluentValidation, xUnit.

## Запуск
1. `dotnet ef database update`
2. `dotnet run --project ConferenceRoomBooking`
3. Swagger UI: https://localhost:5001/swagger

## Бизнес - задачи
- Управление залами и услугами (CRUD, soft delete с сохранением истории)
- Поиск свободных залов по дате/времени/вместимости
- Бронирование с защитой от двойных броней (транзакции + индексы)
- Тарифная сетка: пик (12–14) +15%, вечер (18–23) −20%, утро (6–9) −10%
- Отчёты: загруженность залов, выручка по месяцам, популярные услуги

## Технические решения
Слоистая архитектура: Domain / DTO / Services / Controllers (SRP, DIP)
Тарифы — расширяемый список правил (OCP)
Value object BookingPeriod — единое правило пересечения интервалов
Защита от двойного бронирования: Serializable-транзакция + индекс
Своя иерархия исключений + глобальный обработчик (ProblemDetails)
Soft delete залов, Decimal для денег, UTC для времени

#Эндпоинты

Метод	Путь	Описание
POST	/api/rooms	создать зал
GET	/api/rooms/{id}	получить зал
PUT	/api/rooms/{id}	редактировать зал
DELETE	/api/rooms/{id}	удалить (soft)
POST	/api/bookings/search	поиск свободных залов
POST	/api/bookings	бронирование
POST	/api/bookings/quote	расчёт стоимости
DELETE	/api/bookings/{id}	отмена брони
GET	/api/reports/occupancy?from=&to=	загруженность залов
GET	/api/reports/popular-services	топ услуг
GET	/api/reports/revenue	выручка по месяцам

Быстрый smoke-тест в Swagger:

GET /api/rooms — три зала из сидов.
POST /api/bookings с телом { "roomId": "<id Зал А>", "startsAt": "<завтра> T10:00:00Z", "durationHours": 2, "serviceNames": ["Проектор"] } → 201, TotalPrice 4500 (2×2000 + 500).
Повторить тот же запрос → 409 Conflict (защита от двойного бронирования).
POST /api/bookings/quote на 19:00 → вечерний тариф 1600 грн/час.
