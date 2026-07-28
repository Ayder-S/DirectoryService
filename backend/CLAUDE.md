# DirectoryService — backend

Учебный проект. Общие правила репозитория (язык, git) — в корневом `CLAUDE.md`.

## Архитектурный курс: CQRS-lite

- **Запись (commands) → EF Core.** `DirectoryServiceDbContext` работает как Unit of Work,
  единая граница сохранения — `ITransactionManager`.
- **Чтение (queries) → `IReadDbContext` / Dapper.** Плоские DTO из `DS.Contracts`,
  проекция через `Select` без трекинга.

Структурный CQRS (MediatR, `TransactionBehavior`, FluentMigrator) — осознанно отложен.
Не тащить в текущие задачи.

## Главная ловушка: репозитории не сохраняют

Репозитории **только стейджат**: `Add`/`AddRange` без `SaveChanges`; update — мутация
tracked-сущности доменным методом; delete — load + `Remove` (не `ExecuteDelete`).

Из этого следует: **каждый write-хендлер обязан сам вызвать
`_transactionManager.SaveChangesAsync(ct)`.** Забудешь — эндпоинт вернёт 200, а в БД
ничего не появится, и тест «глазами» этого не покажет. Уже ловили на
`CreateLocationHandler` и `CreateDepartmentLocationHandler`.

Явный `BeginTransactionAsync` нужен только для мульти-флаш сценариев. Один `SaveChanges`
сам по себе атомарен — не оборачивать его в транзакцию ради вида.

## Ошибки

- Возвращаем `Result<T, ErrorsList>` (CSharpFunctionalExtensions), не бросаем исключения.
- Фабрики `Error.Validation/NotFound/Conflict/Failure`, код в формате `entity.reason`
  (`location.name.taken`, `location.not_found`).
- **`SaveChangesAsync` — единственное место, знающее про SQL.** Разбор
  `DbUpdateException` → `PostgresException.SqlState` (23505 → Conflict, 23503 → NotFound)
  живёт только там. Наружу отдаём безопасный `Error` — без текста констрейнтов,
  SQL и стектрейсов.

## Валидация

FluentValidation внутри хендлера, а не через ModelState: в `Program.cs` стоит
`SuppressModelStateInvalidFilter = true`, чтобы невалидный запрос доходил до хендлера
и проверялся его правилами. Валидаторы лежат рядом с командой в папке фичи.

## Регистрация в DI

- Хендлеры (`ICommandHandler<,>`, `ICommandHandler<>`, `IQueryHandler<,>`) подхватываются
  Scrutor'ом в `AddApplication()` — **вручную `AddScoped` для нового хендлера не добавлять.**
- Репозитории и инфраструктура регистрируются руками в `Program.cs`.

## Миграции

EF Core migrations. **Лежат не в `Migrations/`, а в
`src/DS.Infrastructure.Postgresql/Entities/`** (там же `DirectoryServiceDbContextModelSnapshot.cs`).
Стандартная команда создаст вторую папку — всегда указывать выходную явно:

```
dotnet ef migrations add <Name> -o Entities \
  -p src/DS.Infrastructure.Postgresql -s src/DS.WebApi
```

Накатываются из UI EF Core в Rider; из терминала — `dotnet ef database update` с теми же
`-p`/`-s`. Автоприменения на старте нет (`Migrate()`/`EnsureCreated()` в коде не вызываются) —
схему обновлять руками.

## Контроллеры

Тонкие: получают хендлер через `[FromServices]`, собирают команду, возвращают
`EndpointResult<T>`. Никакой логики, никаких обращений к репозиториям.

## Известные грабли

- **Версии EF в lockstep.** `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`,
  `.Design`, `Microsoft.Extensions.Logging.Abstractions` — строго одна мажорная линейка (10.x).
  Рассинхрон даёт `MissingMethodException: ...AbstractionsStrings.ArgumentIsEmpty` на любом
  EF-запросе. Это не баг кода запроса — не искать причину в LINQ.
- **Soft-delete недоделан намеренно.** `GetById` не фильтрует `IsActive`, поэтому «удалённая»
  сущность остаётся редактируемой, а повторный DELETE даёт 200 вместо 404. Это отложено
  до отдельной темы курса — не «чинить» попутно.