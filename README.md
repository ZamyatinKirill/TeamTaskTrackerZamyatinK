# Командный трекер задач

Учебный проект по объектно-ориентированному программированию.
Веб-система для управления командной работой над проектами на **C# / .NET 8 / Blazor Server** с авторизацией на **ASP.NET Core Identity**.

Внешний вид и структура — как у стандартного шаблона Blazor с учётными записями: боковая панель, пункт «Мои задачи», страницы входа и регистрации.

## Возможности

- **Регистрация и вход** (email + пароль), выход, «запомнить меня». Все страницы, кроме входа и регистрации, доступны только после входа.
- **Мои задачи** (главная страница): задачи, назначенные на вас, по всем проектам; счётчики по статусам, просроченные, быстрая смена статуса, ссылка сразу на нужную задачу на доске.
- **Проекты**: список с прогрессом и статистикой, создание нового проекта (создатель становится владельцем).
- **Канбан-доска** проекта: «К выполнению» → «В работе» → «На проверке» → «Готово»; создание и редактирование задач, приоритет, срок, исполнитель, фильтры, подсветка просроченных.
- **Отслеживание статуса**: перемещение карточек кнопками ◀ ▶ или выбором статуса; **история изменений** (кто, когда, откуда и куда).
- **Комментарии** к задачам.
- **Реальное время**: если открыть приложение в двух окнах под разными пользователями, изменения одного сразу видны другому без перезагрузки.
- **Права**: менять задачи и комментировать могут только участники проекта; добавлять участников — владелец проекта или менеджер.

## Запуск

Требуется [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd TeamTaskTracker
dotnet run
```

Откройте `http://localhost:5148`. В Visual Studio: открыть `TeamTaskTracker.csproj` → профиль **http** → F5.

### Демо-аккаунты (только в режиме Development)

При запуске из Visual Studio или командой `dotnet run` (режим Development) создаются демонстрационные данные и учётные записи. Пароль у всех — `Demo123`.

| Email | Имя | Роль |
|---|---|---|
| anna@team.local | Анна Иванова | менеджер |
| petr@team.local | Пётр Смирнов | участник |
| maria@team.local | Мария Кузнецова | участник |
| dmitry@team.local | Дмитрий Орлов | участник |

Можно также зарегистрировать нового пользователя на странице «Регистрация». Чтобы проверить работу нескольких пользователей, откройте второе окно браузера в режиме инкогнито и войдите под другой учётной записью.

> Данные (учётные записи, проекты, задачи) хранятся в памяти и при перезапуске сбрасываются. В режиме Production демо-данные и демо-аккаунты не создаются.

## Структура проекта

```
TeamTaskTracker/
├── Models/                         # предметная область (классы)
│   ├── Entity.cs                   # базовый класс + DomainException
│   ├── User.cs                     # пользователь трекера
│   ├── Project.cs                  # проект
│   ├── TaskItem.cs                 # задача
│   ├── Comment.cs                  # комментарий + StatusChange (запись истории)
│   └── Enums.cs                    # статусы, приоритеты, роли + методы отображения
├── Services/
│   ├── ITaskTrackerService.cs      # интерфейс сервиса трекера
│   ├── TaskTrackerService.cs       # реализация (в памяти), демо-данные, событие Changed
│   ├── CurrentUserService.cs       # какой пользователь трекера сейчас вошёл
│   └── DemoAccounts.cs             # демо-аккаунты (Development)
├── Identity/                       # авторизация
│   ├── ApplicationUser.cs          # учётная запись (наследник IdentityUser)
│   ├── InMemoryUserStore.cs        # хранилище учётных записей в памяти
│   ├── RussianIdentityErrorDescriber.cs  # сообщения об ошибках на русском
│   └── IdentityRevalidatingAuthenticationStateProvider.cs
├── Components/
│   ├── App.razor, Routes.razor     # корень приложения, маршрутизация с авторизацией
│   ├── Layout/                     # MainLayout (боковая панель), NavMenu
│   ├── Account/                    # Login.razor, Register.razor
│   ├── Pages/                      # Home (Мои задачи), Projects, ProjectBoard
│   ├── Tasks/TaskDetails.razor     # окно задачи: статус, комментарии, история
│   └── Shared/Avatar.razor
└── Program.cs                      # регистрация сервисов, аутентификация, выход
```

## Как устроена авторизация

- Используется **ASP.NET Core Identity** (`UserManager`, `SignInManager`, хэширование паролей, cookie-вход). Пакеты NuGet не нужны — всё входит в ASP.NET Core 8.
- Учётная запись `ApplicationUser` хранится в `InMemoryUserStore` (реализует интерфейсы хранилищ Identity). Чтобы хранить в базе данных, достаточно заменить его на Entity Framework Core (`AddEntityFrameworkStores`) — остальной код не меняется.
- **Связь аккаунта и пользователя трекера:** у `ApplicationUser` и у `Models.User` один и тот же `Id`. При регистрации создаются оба объекта; после входа `CurrentUserService` находит объект `User` по `Id` из данных аутентификации.
- Страницы защищены атрибутом `[Authorize]`; неавторизованный пользователь перенаправляется на `/Account/Login`.
- Страницы входа и регистрации выводятся как обычные серверные (без интерактивности), потому что им нужен `HttpContext` для установки cookie (см. `App.razor`).
- Выход — POST-запрос с токеном защиты от CSRF (кнопка «Выйти» в меню).
- Защита от открытого перенаправления: после входа разрешены только адреса этого же сайта.

## Диаграмма классов

```mermaid
classDiagram
    class Entity {
        <<abstract>>
        +Guid Id
        +DateTime CreatedAt
    }
    class User {
        +string Name
        +string Email
        +UserRole Role
        +string Initials
        +bool IsManager
    }
    class Project {
        +string Name
        +string Description
        +User Owner
        +IReadOnlyList~User~ Members
        +IReadOnlyList~TaskItem~ Tasks
        +int ProgressPercent
        +AddMember(User)
        +CreateTask(...) TaskItem
        +IsMember(User) bool
        +CanManage(User) bool
        +GetTasks(TaskItemStatus)
    }
    class TaskItem {
        +string Title
        +string Description
        +TaskPriority Priority
        +TaskItemStatus Status
        +User Assignee
        +DateTime? Deadline
        +bool IsOverdue
        +IReadOnlyList~Comment~ Comments
        +IReadOnlyList~StatusChange~ History
        +ChangeStatus(TaskItemStatus, User) bool
        +AddComment(User, string) Comment
        +AssignTo(User)
        +Update(...)
    }
    class Comment {
        +User Author
        +string Text
    }
    class StatusChange {
        <<record>>
        +TaskItemStatus From
        +TaskItemStatus To
        +User ChangedBy
        +DateTime At
    }
    class ITaskTrackerService {
        <<interface>>
        +event Changed
        +RegisterUser(...)
        +FindUser(Guid)
        +GetAssignedTasks(User)
        +CreateProject(...)
        +CreateTask(...)
        +ChangeStatus(...)
        +AddComment(...)
    }
    class TaskTrackerService
    class CurrentUserService {
        +User? Current
        +EnsureLoadedAsync()
    }
    class ApplicationUser {
        <<IdentityUser>>
        +string Id
        +string Email
    }
    class InMemoryUserStore

    Entity <|-- User
    Entity <|-- Project
    Entity <|-- TaskItem
    Entity <|-- Comment
    Project "1" o-- "*" TaskItem
    Project "1" o-- "*" User : участники
    Project --> User : владелец
    TaskItem "1" *-- "*" Comment
    TaskItem "1" *-- "*" StatusChange
    TaskItem --> User : исполнитель, автор
    ITaskTrackerService <|.. TaskTrackerService
    TaskTrackerService o-- Project
    TaskTrackerService o-- User
    CurrentUserService ..> ITaskTrackerService
    ApplicationUser .. User : одинаковый Id
    InMemoryUserStore o-- ApplicationUser
```

## Где в проекте применены принципы ООП

| Принцип | Как реализован |
|---|---|
| **Инкапсуляция** | Свойства имеют `private set`; статус задачи меняется только методом `TaskItem.ChangeStatus`, который заодно пишет историю. Коллекции наружу отдаются как `IReadOnlyList<T>`, изменить их можно только методами `AddComment`, `CreateTask`, `AddMember`. Конструкторы проверяют входные данные и бросают `DomainException`. |
| **Наследование** | Все сущности наследуются от абстрактного `Entity` (общие `Id` и `CreatedAt`). `ApplicationUser` наследует `IdentityUser`. |
| **Полиморфизм / абстракция** | Интерфейс `ITaskTrackerService` отделяет интерфейс пользователя от хранения данных. `InMemoryUserStore` реализует интерфейсы хранилищ Identity (`IUserStore`, `IUserPasswordStore`, …) — его можно заменить другим хранилищем без изменения кода входа. `RussianIdentityErrorDescriber` переопределяет сообщения базового класса. |
| **Композиция / агрегация** | `Project` содержит задачи и участников; `TaskItem` содержит комментарии и историю статусов. |
| **Неизменяемость** | `StatusChange` — `record`; `Comment` после создания не меняется. |
| **Внедрение зависимостей (DI)** | `TaskTrackerService` и `InMemoryUserStore` — singleton (общие данные для всей команды), `CurrentUserService` — scoped (свой для каждого подключения). Регистрация в `Program.cs`. |
| **События** | `ITaskTrackerService.Changed` — страницы подписываются и перерисовываются у всех пользователей при любом изменении данных. |

## Как работает «реальное время»

Blazor Server держит соединение браузера с сервером (SignalR). Сервис данных — один на всё приложение.
После любого изменения он вызывает событие `Changed`; каждая открытая страница подписана на него и вызывает
`InvokeAsync(StateHasChanged)`, поэтому интерфейс обновляется у всех подключённых пользователей сразу.
Потокобезопасность: изменения выполняются под `lock`, а внутренние коллекции — `ImmutableList<T>`, которые при изменении
заменяются целиком, поэтому чтение из других потоков безопасно.

## Идеи для развития

- Хранение в базе данных (Entity Framework Core + SQLite): учётные записи, проекты и задачи сохранялись бы между запусками.
- Подтверждение email, восстановление пароля, блокировка после неудачных попыток входа.
- Перетаскивание карточек (drag & drop), удаление задач, уведомления.
- Модульные тесты (xUnit) для классов из `Models/`.
