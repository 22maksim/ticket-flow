# Архитектурный обзор — TicketFlow

## 1. Принципы

- **Слоистая архитектура.** Чёткое разделение на Domain → Storage → Services → UI. Зависимости направлены сверху вниз: UI знает о Services, Services о Storage, Storage о Domain. Обратных зависимостей нет.
- **Один проект — один исполняемый файл.** Для учебной задачи мульти-проектная структура избыточна; код разделён по папкам и пространствам имён.
- **Никаких внешних NuGet-зависимостей.** Используются только стандартные пакеты .NET: `System.Text.Json`, `System.Security.Cryptography`. Это упрощает оффлайн-сборку и защиту проекта.

## 2. Карта слоёв

```
┌────────────────────────────────────────────────────────────┐
│                          UI                                │
│  Program → MenuRouter → MenuScreen (abstract)              │
│           ├── LoginScreen                                  │
│           ├── CustomerMenu  ┐                              │
│           ├── AgentMenu     │  + ConsoleHelper             │
│           └── AdminMenu     │  + InputValidator            │
│                             │  + TicketListScreen          │
│                             │  + TicketDetailScreen        │
└─────────────────────────────┼──────────────────────────────┘
                              ▼
┌────────────────────────────────────────────────────────────┐
│                       Services                             │
│   AuthService  UserService  TicketService                  │
│   CommentService            ReportService                  │
└─────────────────────────────┬──────────────────────────────┘
                              ▼
┌────────────────────────────────────────────────────────────┐
│                       Storage                              │
│   IRepository<T>  ←  JsonRepository<T>                     │
│                       │                                    │
│                       ▼                                    │
│   DataContext (Users, Tickets, Comments)                   │
└─────────────────────────────┬──────────────────────────────┘
                              ▼
┌────────────────────────────────────────────────────────────┐
│                       Domain                               │
│   Entities: User, Ticket, Comment (всё implements IEntity) │
│   Enums:    UserRole, TicketStatus, Priority,              │
│             TicketCategory                                 │
└────────────────────────────────────────────────────────────┘
```

## 3. Ключевые решения

### 3.1. Generic-репозиторий

Один `JsonRepository<T> : IRepository<T>` обслуживает любую сущность, реализующую `IEntity`. Это убирает копипаст между файлами `users.json`, `tickets.json`, `comments.json` и хорошо демонстрирует обобщения (generics) на защите.

### 3.2. `init`-аксессоры вместо `private set`

Поля `Id` и `CreatedAt` помечены `init`. Это сохраняет инкапсуляцию (после конструктора нельзя изменить) и одновременно позволяет `System.Text.Json` восстанавливать их при десериализации (с `private set` дефолтная reflection-сериализация в STJ не работает).

### 3.3. Перегрузка `Search`

Три перегрузки `TicketService.Search` — по `string`, `TicketStatus`, `Priority` — это явная демонстрация перегрузки методов из требований ИЗ. Каждая перегрузка читается без сюрпризов.

### 3.4. Наследование `MenuScreen`

`MenuScreen` — абстрактный базовый класс. Метод `Render()` виртуальный (общий каркас экрана), а `MenuItems()` и `HandleChoice(int)` — абстрактные. Каждый наследник (`LoginScreen`, `CustomerMenu`, `AgentMenu`, `AdminMenu`) переопределяет только специфику. Полиморфизм работает через единый цикл в `MenuRouter`.

### 3.5. Каскадное удаление

- Удаление пользователя → у его заявок `AssigneeId = null` (сами заявки сохраняются: данные клиента важны).
- Удаление заявки → удаляются все её комментарии (бесхозные комментарии не имеют смысла).

### 3.6. Локация данных

При запуске `Program.ResolveDataDirectory` ищет каталог решения вверх по дереву. Поэтому `dotnet run` из любой подпапки и запуск собранного `.exe` из `bin/Debug/...` оба используют одну и ту же папку `data/` в корне репозитория. Можно переопределить флагом `--data <путь>`.

## 4. Соответствие требованиям ИЗ

См. таблицу в `docs/05-test-scenarios.md` («Языковые конструкции — где увидеть в работе»).

## 5. Что добавить в реальной разработке

- **СУБД** (PostgreSQL/SQLite) вместо JSON-файлов; репозитории остаются те же благодаря `IRepository<T>`.
- **ASP.NET Core Web API** + клиент (React/Blazor) поверх существующих сервисов.
- **JWT-аутентификация** вместо локального хранения хеша.
- **Background worker** для напоминаний и автозакрытия (SLA-таймеры).
- **Логирование** через `Microsoft.Extensions.Logging` и **DI** через `Microsoft.Extensions.DependencyInjection`.
- **Тесты:** xUnit + покрытие сервисов; интеграционные тесты репозитория с временной папкой.

## 6. Граф зависимостей сервисов и UI

```
Program
  └─► DataContext ──► JsonRepository<User>
                  ├─► JsonRepository<Ticket>
                  └─► JsonRepository<Comment>
  └─► AppContext (фасад)
        ├─► AuthService     ─┐
        ├─► UserService      ├─► DataContext
        ├─► TicketService    │
        ├─► CommentService   │
        └─► ReportService   ─┘
  └─► MenuRouter ──► (Login/Customer/Agent/Admin)Menu : MenuScreen
```
