# Ветеринарная клиника

Лабораторные по курсу «Разработка корпоративных приложений», вариант 51.
Репозиторий курса: https://github.com/itsecd/enterprise-development

Предметная область — ветеринарная клиника. База в третьей лабораторной — PostgreSQL, обмен с генератором данных в четвёртой — Kafka.

## О чём проект

Клиника записывает питомцев на приём к врачам.

У питомца есть кличка, порода, дата рождения и вес. Порода — справочник и привязана к виду животного, поэтому вид питомца берётся из породы. У владельца ФИО, телефон и адрес, животных может быть несколько. У врача номер паспорта, ФИО, год рождения, стаж и специализация. Специализация тоже справочник и тоже с видом животных.

Запись на приём связывает питомца и врача: когда, в каком кабинете и повторный это приём или нет. В следующих лабораторных эта запись будет контрактом.

## Лабораторная 1

Объектная модель и тестовые данные в памяти: 14 пород, 13 специализаций, 12 владельцев, 16 питомцев, 13 врачей и 31 запись. Пять запросов из задания — в `tests/VetClinic.Tests/VetClinicQueryTests.cs`.

«Текущий месяц» там не берётся из `DateTime.Now`. В данных есть опорная дата `VetClinicSeedData.ReferenceDate`, 15 сентября 2026. Иначе набор приёмов разъехался бы с днём, когда запускаешь тесты.

## Лабораторная 2

Сервер с CRUD по тем же сущностям и с теми же аналитическими запросами. На этом этапе хранение было в памяти; в третьей лабораторной оно заменено на PostgreSQL. Стартовые данные те же, из `VetClinicSeedData`.

Вид у породы и специализации nullable и обязателен при создании. Если его не передать, у перечисления подставится первый элемент, и это уже не «поле пустое».

Номера выдаёт счётчик. Удалённый идентификатор заново не используется.

Запуск:

```
dotnet run --project src/VetClinic.Api
```

Swagger: http://localhost:5081/swagger

Маршруты:

- CRUD: `/api/breeds`, `/api/specializations`, `/api/owners`, `/api/pets`, `/api/veterinarians`, `/api/appointments`
- питомцы владельца: `/api/owners/{id}/pets`
- приёмы питомца: `/api/pets/{id}/appointments`
- приёмы и питомцы врача: `/api/veterinarians/{id}/appointments`, `/api/veterinarians/{id}/pets`
- врачи специализации: `/api/specializations/{id}/veterinarians`
- породы, специализации и врачи вида: `/api/species/{species}/breeds`, `/api/species/{species}/specializations`, `/api/species/{species}/veterinarians`
- аналитика: `/api/analytics/veterinarians?species=Cat`, `/api/analytics/veterinarians/{id}/pets`, `/api/analytics/breeds/{id}/follow-ups`, `/api/analytics/owners/with-several-pets`, `/api/analytics/appointments?roomNumber=101`

Запрос приёмов за текущий месяц на сервере смотрит локальное время процесса. В тесте этого запроса время зафиксировано на 15 сентября 2026, чтобы кабинет 101 сверялся с сентябрьскими записями.

## Лабораторная 3

Хранение перенесено из памяти в PostgreSQL. Доступ к данным — EF Core 10 и Npgsql, миграции лежат в `src/VetClinic.Infrastructure.Postgres/Migrations`. Начальные данные входят в миграцию `InitialCreate`, отдельного скрипта заполнения нет.

Таблицы и связи:

- `breeds` — породы, уникальная пара `(name, species)`;
- `specializations` — специализации, уникальная пара `(name, species)`;
- `owners` — владельцы;
- `pets` — питомцы, внешние ключи на породу и владельца, проверка `weight > 0`;
- `veterinarians` — врачи, уникальный номер паспорта, внешний ключ на специализацию;
- `appointments` — приёмы, внешние ключи на питомца и врача, индекс `(room_number, visit_date_time)`.

Удаление справочников и связанных сущностей ограничено (`ON DELETE RESTRICT`): породу с питомцами, специализацию с врачами, владельца с питомцами, питомца или врача с приёмами удалить нельзя. Те же правила проверяются в репозиториях, чтобы вернуть 409, а не ошибку базы.

Перечисления хранятся строками (`Cat`, `Dog`, ...), дата и время приёма — `timestamp` без часового пояса, потому что в предметной области это местное время клиники.

```mermaid
erDiagram
    breeds ||--o{ pets : "breed_id"
    owners ||--o{ pets : "owner_id"
    specializations ||--o{ veterinarians : "specialization_id"
    pets ||--o{ appointments : "pet_id"
    veterinarians ||--o{ appointments : "veterinarian_id"

    breeds {
        int id PK
        varchar name
        varchar species
    }
    owners {
        int id PK
        varchar full_name
        varchar phone_number
        varchar address
    }
    pets {
        int id PK
        int breed_id FK
        int owner_id FK
        varchar name
        date birth_date
        double weight
    }
    specializations {
        int id PK
        varchar name
        varchar species
    }
    veterinarians {
        int id PK
        int specialization_id FK
        varchar passport_number
        varchar full_name
        int birth_year
        int experience_years
    }
    appointments {
        int id PK
        int pet_id FK
        int veterinarian_id FK
        timestamp visit_date_time
        varchar room_number
        boolean is_follow_up
    }
```

### Запуск через Aspire

```
dotnet run --project src/VetClinic.AppHost --launch-profile http
```

Aspire поднимает контейнер PostgreSQL, создаёт базу `vetclinic`, запускает API и передаёт ему строку подключения. API при старте применяет миграции.

- Dashboard: http://localhost:15100
- Swagger: http://localhost:5081/swagger
- Проверка состояния: http://localhost:5081/health

При каждом запуске AppHost создаётся отдельный контейнер PostgreSQL с чистой базой.

### Запуск без Aspire

Если нужен только сервер, базу можно поднять в Docker:

```
docker run --rm -d --name vetclinic-postgres \
  -e POSTGRES_PASSWORD=postgres \
  -e POSTGRES_DB=vetclinic \
  -p 5432:5432 \
  postgres:18

dotnet run --project src/VetClinic.Api
```

Строка подключения для локального запуска лежит в `src/VetClinic.Api/appsettings.Development.json`. Через Aspire она переопределяется переменной окружения.

### Миграции

```
dotnet tool restore

# Для design-time команд фабрике нужна строка подключения.
export ConnectionStrings__vetclinic='Host=localhost;Port=5432;Database=vetclinic;Username=postgres;Password=postgres'

dotnet ef migrations add <Имя> \
  --project src/VetClinic.Infrastructure.Postgres \
  --startup-project src/VetClinic.Infrastructure.Postgres

dotnet ef database update \
  --project src/VetClinic.Infrastructure.Postgres \
  --startup-project src/VetClinic.Infrastructure.Postgres
```

При обычном запуске сервера `MigrateClinicDatabaseAsync` применяет миграции автоматически и несколько раз повторяет попытку, пока PostgreSQL поднимается.

## Лабораторная 4

Добавлен отдельный сервис генерации контрактов и обмен через Kafka.

- `VetClinic.Generator` — консольное приложение на .NET 10. Оно использует Bogus и Confluent.Kafka и ссылается только на общую библиотеку контрактов и ServiceDefaults, без ссылок на API, Application или Infrastructure.
- `AppointmentContract` и связанные с ним `OwnerContract`, `PetContract`, `VeterinarianContract` лежат в `VetClinic.Contracts/Messages`.
- Генератор создаёт владельца, питомца, врача и запись на приём, сериализует контракт в JSON и отправляет его в топик `vetclinic.appointments`.
- Если Kafka недоступна, генератор повторяет отправку с экспоненциальной задержкой. Консьюмер в `VetClinic.Infrastructure.Kafka` тоже переподключается к брокеру с задержкой.
- `AppointmentConsumer` в `VetClinic.Infrastructure.Kafka` читает топик, а `AppointmentImportService` сохраняет владельца, питомца, врача и приём в одной транзакции Serializable.
- Таблица `processed_contracts` хранит `ExternalId` уже обработанных контрактов. Поэтому повторная доставка сообщения не создаёт дубликаты.
- Некорректные сообщения отправляются в топик `vetclinic.appointments.invalid`, чтобы не блокировать очередь.
- Aspire AppHost запускает PostgreSQL, Kafka и генератор; API ждёт готовности базы и брокера.

Запуск:

```
dotnet run --project src/VetClinic.AppHost --launch-profile http
```

Через несколько секунд после старта в API начнут появляться новые владельцы, питомцы, врачи и приёмы: генератор отправляет один контракт примерно раз в 5 секунд.

Проверить:

```
curl http://localhost:5081/api/appointments
curl http://localhost:5081/api/owners
```

Адрес Kafka Aspire передаёт сам через `WithReference(kafka)` — фиксированный порт в коде не нужен. Генератор можно отключить переменной `Generation__Enabled=false`, если нужно оставить только API и брокер.

### Тесты

Юнит-тесты репозиториев работают на SQLite в памяти. Интеграционные тесты API запускают AppHost через `DistributedApplicationTestingBuilder`, поднимают PostgreSQL и Kafka, но отключают генератор, чтобы проверять стабильный seed. В тестах 58 проверок: пять аналитических запросов, CRUD, импорт контракта, правила предметной области и коды ответов API.

## Лабораторная 5

Добавлен клиент на Blazor WebAssembly — `VetClinic.Client`.

- Клиент обращается к REST API через `ClinicApiClient`.
- Реализованы страницы обзора, приёмов, питомцев, владельцев, врачей, пород и специализаций.
- На странице приёмов можно создать, изменить и удалить запись через API.
- Клиент запускается вместе с остальными проектами в Aspire AppHost.
- API разрешает CORS для адреса клиента, который передаёт AppHost через `Client__Origin`, и для loopback-адресов локальной разработки.

AppHost запускает клиент на `http://localhost:5226`, API — на `http://localhost:5081`. Клиент не открывает браузер автоматически: переходи к нему по endpoint клиента в dashboard Aspire или по адресу выше. Адрес API для клиента задаётся в `src/VetClinic.Client/wwwroot/appsettings.json`.

## Сборка и тесты

Нужен .NET SDK 10 и Docker для интеграционных тестов.

```
dotnet build VetClinic.slnx --configuration Release
dotnet test --solution VetClinic.slnx --configuration Release --no-build
```

Ключ `--solution` нужен, потому что тесты запускаются через Microsoft Testing Platform.

Проекты: `VetClinic.Domain` — сущности и данные, `VetClinic.Contracts` — DTO, `VetClinic.Application` — службы, `VetClinic.Infrastructure.Postgres` — EF Core, репозитории и миграции, `VetClinic.Infrastructure.Kafka` — консьюмер Kafka, `VetClinic.Api` — сервер, `VetClinic.AppHost` — оркестратор Aspire, `VetClinic.ServiceDefaults` — общие настройки Aspire, `VetClinic.Generator` — генератор контрактов, `VetClinic.Client` — Blazor WebAssembly-клиент, `VetClinic.Tests` — тесты.
