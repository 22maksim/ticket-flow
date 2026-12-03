## Просмотр превью диаграммы alt + D

# TicketFlow — учёт заявок в техподдержку

Учебный проект в рамках практики ПМ.01 «Разработка модулей программного обеспечения для компьютерных систем» (специальность 09.02.07).

Консольное приложение на C# / .NET с многоролевым доступом (Customer / Agent / Admin), JSON-хранилищем, статусами и приоритетами заявок, комментариями и отчётами для администратора.

## Запуск

```powershell
dotnet build TicketFlow.slnx
dotnet run --project src/TicketFlow.App
```

При первом запуске будет создан каталог `data/` со стартовыми пользователями и тремя демо-заявками. Учётки для входа печатаются на стартовом экране (см. также `docs/05-test-scenarios.md`).

```
admin     / admin123     (Admin)
agent1    / agent123     (Agent)
agent2    / agent123     (Agent)
customer1 / customer123  (Customer)
customer2 / customer123  (Customer)
```

Альтернативный каталог данных (для чистого прогона тестов):

```powershell
dotnet run --project src/TicketFlow.App -- --data ./data-test
```

## Структура

```
TicketFlow/
├── TicketFlow.slnx
├── src/TicketFlow.App/
│   ├── Program.cs                       # Entry point + Seeder
│   ├── Domain/
│   │   ├── Entities/  (User, Ticket, Comment, IEntity)
│   │   └── Enums/     (UserRole, TicketStatus, Priority, TicketCategory)
│   ├── Storage/
│   │   ├── IRepository.cs
│   │   ├── JsonRepository.cs
│   │   └── DataContext.cs
│   ├── Services/
│   │   ├── AuthService.cs               # SHA256, регистрация, логин
│   │   ├── UserService.cs
│   │   ├── TicketService.cs             # 3 перегрузки Search
│   │   ├── CommentService.cs
│   │   └── ReportService.cs
│   └── UI/
│       ├── ConsoleHelper.cs             # цветной вывод, таблицы
│       ├── InputValidator.cs            # int/string/enum/password
│       ├── MenuRouter.cs
│       └── Screens/                     # MenuScreen + наследники
├── data/                                # JSON-файлы (создаются на лету)
└── docs/
    ├── 01-domain-analysis.md
    ├── 02-uml-class-diagram.puml
    ├── 03-uml-use-case-diagram.puml
    ├── 04-uml-sequence-diagram.puml
    ├── 05-test-scenarios.md
    ├── 06-architecture-overview.md
    └── 07-presentation-outline.md
```

## Стек

- C# 12 / .NET 10 (целится на LTS-совместимое API; план изначально предусматривал .NET 8)
- `System.Text.Json` — сериализация
- `System.Security.Cryptography.SHA256` — хеширование паролей
- PlantUML — UML-диаграммы

## Документация

См. папку `docs/`. Главные файлы для защиты:

- **`01-domain-analysis.md`** — анализ предметной области, бизнес-правила, модель.
- **`02-...puml`, `03-...puml`, `04-...puml`** — три UML-диаграммы (класс, варианты использования, последовательность).
- **`05-test-scenarios.md`** — 18 сценариев тестирования и таблица соответствия требованиям ИЗ.
- **`06-architecture-overview.md`** — архитектурный обзор и обоснование решений.
- **`07-presentation-outline.md`** — структура презентации PowerPoint.
