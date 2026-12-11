# WorkshopDemo: Clean Architecture та DDD

Невеликий ASP.NET Core API для запису людей на практичні майстер-класи. Для прикладу я взяв гончарство: організатор створює зустріч з обмеженою кількістю місць, а учасник може зареєструватися один раз.

## Межі предметної області

У системі є два bounded context. **Workshop Management** зберігає майстер-класи та реєстрації, перевіряє місткість і не допускає повторного запису. **Attendee Registry** відповідає за профілі, контакти та стан учасника. Цей проєкт реалізує перший контекст і зберігає тільки `AttendeeId`, отриманий від реєстру.

Контракт між контекстами - запит `POST /workshops/{id}/registrations` з полем `attendeeId`. Реєстр передає ідентифікатор, а Workshop Management не копіює модель профілю і не бере на себе її правила. У навчальному прикладі профілів другого контексту немає, тому для запитів використовується UUID.

## Доменна модель

`Workshop` є коренем агрегату. Через `RegisterAttendee` він перевіряє непорожній Id учасника, відсутність повторної реєстрації та наявність вільного місця. Колекція `Registration` змінюється лише через корінь агрегату. `WorkshopTitle` - незмінний Value Object: він обрізає пробіли, перевіряє довжину та порівнюється за значенням.

## Шари рішення

```text
src/CourseDemo.Domain          сутності, Value Object та бізнес-правила
src/CourseDemo.Application     сценарії, DTO, IWorkshopRepository та IUnitOfWork
src/CourseDemo.Infrastructure  SQLite, EF Core, репозиторій та Unit of Work
src/CourseDemo.WebApi          HTTP-маршрути й складання залежностей
tests/CourseDemo.Checks        консольні перевірки правил та збереження
```

Залежності йдуть усередину: `Application -> Domain`, `Infrastructure -> Application`, `WebApi -> Application, Infrastructure`. Domain не посилається на інші шари. Контракти `IWorkshopRepository` та `IUnitOfWork` належать Application, а класи `SqliteWorkshopRepository` та `EfUnitOfWork` реалізують їх в Infrastructure. Контролери API передають сценарії в `WorkshopService` і не містять правил предметної області.

## Запуск

Потрібен .NET 10 SDK. З папки рішення:

```powershell
dotnet restore CourseDemo.slnx
dotnet build CourseDemo.slnx
dotnet run --project src/CourseDemo.WebApi -- --urls http://localhost:5080
```

Відкрийте `http://localhost:5080/workshops`, щоб переглянути майстер-класи. Скрипт `demo.ps1 -StepByStep` надсилає запити для успішної реєстрації, дубліката й перевірки місткості.

## API

`GET /workshops` повертає список, `GET /workshops/{id}` повертає один майстер-клас. Створення виконується через `POST /workshops` з JSON `{"title":"Гончарство","description":"Практика","capacity":2}`. Для реєстрації наявного учасника викликається `POST /workshops/{id}/registrations` з JSON `{"attendeeId":"11111111-1111-1111-1111-111111111111"}`.

Доменне правило повертається як HTTP 400, відсутній майстер-клас - 404, конфлікт паралельного запису - 409. SQLite зберігає дані у `src/CourseDemo.WebApi/workshops.db`.

## Події

Після збереження майстер-класу сценарій створює `WorkshopCreatedEvent`, а після реєстрації учасника - `AttendeeRegisteredToWorkshopEvent`. Обидві події зберігають тільки факт і потрібні для реакції дані. Їх публікацію задає інтерфейс `IEventPublisher` у шарі Application.

API реєструє `EventPublisher`, який знаходить обробники події через контейнер залежностей. Окремі обробники записують інформацію про створення майстер-класу та реєстрацію учасника в журнал ASP.NET Core. Сценарій не знає про ці обробники й не викликає їх напряму. У прикладі доставка відбувається в межах запиту після запису в SQLite.

## Перевірка

Команда `dotnet run --project tests/CourseDemo.Checks` запускає консольні перевірки: доменні правила, відновлення даних, паралельне оновлення, публікацію подій і фіксований час подій через `TimeProvider`. Це окремий console-проєкт, `dotnet test` тут не використовується.
## SOLID refactoring

For practical work 3, startup responsibilities were split into focused components. `Program.cs` now wires services and middleware; `WorkshopDatabaseInitializer` creates the database and sample row; `WorkshopExceptionMiddleware` converts known application errors to HTTP responses; and `WorkshopEndpoints` contains the HTTP route declarations. This keeps endpoint changes, startup data setup, and error translation in separate places.

`WorkshopService` previously read timestamps from `DateTimeOffset.UtcNow` directly. It now receives `TimeProvider`, an abstraction supplied by dependency injection, and uses it when publishing events. This keeps event timing deterministic in checks and avoids binding application logic to the machine clock.

The existing behavior remains the same: the sample workshop is created on an empty database, HTTP routes and status codes stay in place, and events are still published after successful saves.

## Практична робота №4: Dependency Injection

У цій версії API працює з контрактом `IWorkshopService`. Маршрути не залежать від класу `WorkshopService`, тому прикладну реалізацію можна замінити або підмінити в окремому середовищі. Сервіс отримує `IWorkshopStore`, `IEventPublisher` і `TimeProvider` через конструктор.

Збірка залежностей налаштована в `Program.cs`, у корені Web API. `WorkshopDbContext`, сховище, прикладний сервіс, ініціалізатор БД та компоненти обробки подій мають життєвий цикл Scoped. Це дає спільний контекст БД у межах запиту та не переносить його між запитами. `TimeProvider.System` зареєстрований як Singleton, бо він не зберігає стан запиту.

`EventPublisher` отримує готові диспетчери обробників через конструктор. Диспетчер працює з конкретним типом події і викликає зареєстровані обробники. Код публікації не звертається до `IServiceProvider` і не виконує пошук сервісів під час роботи.

На старті контейнер перевіряє побудову графа залежностей і правильне використання Scoped-сервісів. Це дозволяє виявити незареєстрований тип або помилку життєвого циклу до обробки запиту.

Для запуску перевірок та API використовуйте команди з розділу «Запуск». У базовому консольному наборі перевіряються доменні правила, запис у SQLite, події та конфлікт паралельних змін.

## Практична робота №5: Repository та Unit of Work

У попередній версії сервіс працював з одним інтерфейсом сховища, який поєднував запити до майстер-класів, додавання і запис змін. У цій практичній я розділив ці обов’язки: `IWorkshopRepository` відповідає за пошук, список та додавання, а `IUnitOfWork` - за збереження змін. Інтерфейси розміщені в Application, тому цей шар не залежить від EF Core чи SQLite.

`SqliteWorkshopRepository` виконує запити через `WorkshopDbContext` і завантажує реєстрації разом із майстер-класом. Сервіс отримує репозиторій і Unit of Work через конструктор. Після створення або реєстрації він передає зміни на збереження через Unit of Work, а подію публікує лише після успішного запису.

`EfUnitOfWork` викликає `SaveChangesAsync` для спільного контексту EF Core. EF Core виконує один виклик збереження в транзакції, тож зміни операції записуються узгоджено. Тут також перетворюється конфлікт версій у зрозумілу помилку прикладного рівня. Реєстрації `IWorkshopRepository` та `IUnitOfWork` мають життєвий цикл Scoped і використовують той самий `WorkshopDbContext` у межах HTTP-запиту.

Консольна перевірка створює майстер-клас, додає учасника, відкриває інший контекст і читає збережений стан. Окремо вона перевіряє, що друга паралельна зміна не записується поверх першої та не створює зайвого місця.
