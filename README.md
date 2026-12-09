# Messenger backend

Бэкенд мессенджера под существующий Angular-фронт. Учебный проект по C#/.NET: сначала ядро без веба, затем ASP.NET Core, PostgreSQL и WebSocket.

## Слои

```text
Messenger.Api (этап 0) ──────► Messenger.Infrastructure
        │                                │
        └────────────► Messenger.Core ◄── Messenger.Tests
```

- `Messenger.Core` — домен, сценарии и порты. Не знает про HTTP, EF Core, JSON и cookie.
- `Messenger.Infrastructure` — адаптеры портов. Сейчас in-memory, на этапе 1 — EF Core + PostgreSQL.
- `Messenger.Tests` — xUnit-тесты домена и сценариев на in-memory адаптерах.

Зависимости идут только к ядру: `Core` не ссылается ни на один проект.

## Команды

```bash
dotnet tool restore   # один раз после клонирования: локальный CSharpier
make format           # форматирование
make check            # CSharpier + сборка + тесты
```

`make check` — источник истины. IDE (Rider, VS Code) не обязательна.

## Принятые решения

- Ядро синхронное; `async`/`await` появятся вместе с EF Core на этапе 1.
- Идентификаторы — `int`: in-memory выдаёт последовательные, PostgreSQL — identity.
- Порты и адаптеры: ядро объявляет интерфейсы, `Infrastructure` их реализует. In-memory репозитории — настоящие адаптеры, а не моки.
- Пароли — только через `IPasswordHasher`; реальный PBKDF2 появится на этапе 0/1.
- Value objects для восьми полей пользователя (`Login`, `Email`, `FirstName`, `LastName`, `Phone`, `PasswordHash`, `DisplayName?`, `AvatarPath?`) с общим базовым `StringValueObject`; валидация формата — на границе API.
- Без ролей, `unread_count`, `last_message` и транзакций — до появления реальной потребности.

## Документы

Вся проектная документация живёт здесь, в `docs/`:

- [`docs/messenger-core-plan.md`](docs/messenger-core-plan.md) — план ядра: этапы, спринты A–D, правила спринта, тесты, чтение.
- [`docs/sprint-a.md`](docs/sprint-a.md) — ТЗ текущего спринта A (аккаунты).
- [`docs/swagger.json`](docs/swagger.json) — контракт API, с которым сверяются ядро и API.

Учебные материалы (уроки, записи, миссия) остаются в воркспейсе `cs-learning/Sandbox`.

## Этапы

- ядро без веба (домен + сценарии + xUnit) — сейчас;
- ASP.NET Core поверх ядра, cookie-сессия, приёмка через e2e — этап 0;
- EF Core + PostgreSQL, хеширование паролей — этап 1;
- WebSocket-сообщения и файлы — этап 2;
- Docker, деплой и CI — этап 3.

## Требования

.NET SDK 10.0.404 — версия закреплена в `global.json`. Проверка: `dotnet --version`.
