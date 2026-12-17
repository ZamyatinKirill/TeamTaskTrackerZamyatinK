using System.Collections.Immutable;
using TeamTaskTracker.Models;

namespace TeamTaskTracker.Services;

/// <summary>
/// Реализация сервиса с хранением данных в памяти. Регистрируется как singleton,
/// поэтому все открытые вкладки браузера видят одни и те же данные,
/// а событие <see cref="Changed"/> обновляет интерфейс у всей команды в реальном времени.
/// </summary>
public class TaskTrackerService : ITaskTrackerService
{
    private readonly object _lock = new();
    private ImmutableList<User> _users = ImmutableList<User>.Empty;
    private ImmutableList<Project> _projects = ImmutableList<Project>.Empty;

    public event Action? Changed;

    public IReadOnlyList<User> Users => _users;
    public IReadOnlyList<Project> Projects => _projects;

    /// <param name="seedDemoData">Заполнить демонстрационными пользователями, проектами и задачами.</param>
    public TaskTrackerService(bool seedDemoData = true)
    {
        if (seedDemoData)
            SeedDemoData();
    }

    public User? FindUser(Guid userId) => _users.FirstOrDefault(u => u.Id == userId);

    public User RegisterUser(Guid id, string name, string email)
    {
        User user;
        lock (_lock)
        {
            if (_users.Any(u => u.Id == id || string.Equals(u.Email, email.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new DomainException("Пользователь с таким email уже существует.");
            user = new User(id, name, email);
            _users = _users.Add(user);
        }
        Changed?.Invoke();
        return user;
    }

    public Project? GetProject(Guid projectId) => _projects.FirstOrDefault(p => p.Id == projectId);

    public IReadOnlyList<AssignedTask> GetAssignedTasks(User user) =>
        _projects
            .SelectMany(p => p.Tasks.Where(t => t.Assignee?.Id == user.Id).Select(t => new AssignedTask(p, t)))
            .OrderByDescending(a => a.Task.Priority)
            .ThenBy(a => a.Task.Deadline ?? DateTime.MaxValue)
            .ToList();

    public Project CreateProject(string name, string description, User owner)
    {
        Project project;
        lock (_lock)
        {
            project = new Project(name, description, owner);
            _projects = _projects.Add(project);
        }
        Changed?.Invoke();
        return project;
    }

    public void AddMember(Guid projectId, User user, User actor)
    {
        lock (_lock)
        {
            var project = RequireProject(projectId);
            if (!project.CanManage(actor))
                throw new DomainException("Добавлять участников может только владелец проекта или менеджер.");
            project.AddMember(user);
        }
        Changed?.Invoke();
    }

    public TaskItem CreateTask(Guid projectId, string title, string description, TaskPriority priority,
                               User author, User? assignee, DateTime? deadline)
    {
        TaskItem task;
        lock (_lock)
        {
            task = RequireProject(projectId).CreateTask(title, description, priority, author, assignee, deadline);
        }
        Changed?.Invoke();
        return task;
    }

    public void UpdateTask(Guid projectId, Guid taskId, string title, string description,
                           TaskPriority priority, DateTime? deadline, User actor)
    {
        lock (_lock)
        {
            var (project, task) = RequireTask(projectId, taskId);
            RequireMember(project, actor);
            task.Update(title, description, priority, deadline);
        }
        Changed?.Invoke();
    }

    public void AssignTask(Guid projectId, Guid taskId, User? assignee, User actor)
    {
        lock (_lock)
        {
            var (project, task) = RequireTask(projectId, taskId);
            RequireMember(project, actor);
            if (assignee is not null && !project.IsMember(assignee))
                throw new DomainException("Исполнитель должен быть участником проекта.");
            task.AssignTo(assignee);
        }
        Changed?.Invoke();
    }

    public void ChangeStatus(Guid projectId, Guid taskId, TaskItemStatus status, User actor)
    {
        bool changed;
        lock (_lock)
        {
            var (project, task) = RequireTask(projectId, taskId);
            RequireMember(project, actor);
            changed = task.ChangeStatus(status, actor);
        }
        if (changed)
            Changed?.Invoke();
    }

    public void AddComment(Guid projectId, Guid taskId, User author, string text)
    {
        lock (_lock)
        {
            var (project, task) = RequireTask(projectId, taskId);
            RequireMember(project, author);
            task.AddComment(author, text);
        }
        Changed?.Invoke();
    }

    // ----- вспомогательные методы -----

    private Project RequireProject(Guid projectId) =>
        GetProject(projectId) ?? throw new DomainException("Проект не найден.");

    private (Project, TaskItem) RequireTask(Guid projectId, Guid taskId)
    {
        var project = RequireProject(projectId);
        var task = project.FindTask(taskId) ?? throw new DomainException("Задача не найдена.");
        return (project, task);
    }

    private static void RequireMember(Project project, User user)
    {
        if (!project.IsMember(user))
            throw new DomainException("Это действие доступно только участникам проекта.");
    }

    // ----- демонстрационные данные -----

    private void SeedDemoData()
    {
        // Фиксированные идентификаторы: учётные записи демо-пользователей создаются с теми же id (см. DemoAccounts).
        var anna = new User(DemoAccounts.AnnaId, "Анна Иванова", "anna@team.local", UserRole.Manager);
        var petr = new User(DemoAccounts.PetrId, "Пётр Смирнов", "petr@team.local");
        var maria = new User(DemoAccounts.MariaId, "Мария Кузнецова", "maria@team.local");
        var dmitry = new User(DemoAccounts.DmitryId, "Дмитрий Орлов", "dmitry@team.local");
        _users = _users.AddRange(new[] { anna, petr, maria, dmitry });

        var site = new Project("Корпоративный сайт", "Редизайн и запуск нового сайта компании.", anna);
        site.AddMember(petr);
        site.AddMember(maria);
        site.AddMember(dmitry);

        var t1 = site.CreateTask("Собрать требования", "Провести интервью с заказчиком и описать User Stories.",
            TaskPriority.High, anna, anna, DateTime.Today.AddDays(-2));
        t1.ChangeStatus(TaskItemStatus.InProgress, anna);
        t1.ChangeStatus(TaskItemStatus.Done, anna);
        t1.AddComment(anna, "Требования согласованы с заказчиком, документ в общей папке.");

        var t2 = site.CreateTask("Сделать макеты главной страницы", "Три варианта макета в Figma.",
            TaskPriority.High, anna, maria, DateTime.Today.AddDays(3));
        t2.ChangeStatus(TaskItemStatus.InProgress, maria);
        t2.AddComment(maria, "Первый вариант готов, делаю второй.");
        t2.AddComment(anna, "Отлично, жду все три к четвергу.");

        var t3 = site.CreateTask("Настроить сервер и CI", "Docker, автоматическая сборка и деплой.",
            TaskPriority.Medium, anna, petr, DateTime.Today.AddDays(7));
        t3.ChangeStatus(TaskItemStatus.InProgress, petr);
        t3.ChangeStatus(TaskItemStatus.Review, petr);

        site.CreateTask("Написать тексты для страниц", "О компании, услуги, контакты.",
            TaskPriority.Low, anna, dmitry, DateTime.Today.AddDays(10));
        site.CreateTask("Подключить аналитику", "Метрика и цели конверсии.",
            TaskPriority.Medium, petr, null, null);

        var app = new Project("Мобильное приложение", "Приложение для клиентов: заказы и уведомления.", petr);
        app.AddMember(anna);
        app.AddMember(dmitry);

        var a1 = app.CreateTask("Спроектировать API", "Описать эндпоинты в OpenAPI.",
            TaskPriority.High, petr, petr, DateTime.Today.AddDays(5));
        a1.ChangeStatus(TaskItemStatus.InProgress, petr);
        app.CreateTask("Экран авторизации", "Вход по e-mail и коду из письма.",
            TaskPriority.Medium, petr, dmitry, DateTime.Today.AddDays(12));

        _projects = _projects.AddRange(new[] { site, app });
    }
}
