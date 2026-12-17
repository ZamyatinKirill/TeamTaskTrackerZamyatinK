using TeamTaskTracker.Models;

namespace TeamTaskTracker.Services;

/// <summary>Задача вместе с проектом, к которому она относится (для списка «Мои задачи»).</summary>
public sealed record AssignedTask(Project Project, TaskItem Task);

/// <summary>
/// Контракт сервиса трекера задач. Интерфейс отделяет интерфейс пользователя (Blazor)
/// от реализации хранения данных (сейчас — в памяти, позже можно заменить на БД).
/// </summary>
public interface ITaskTrackerService
{
    /// <summary>Возникает после любого изменения данных — на него подписываются страницы Blazor.</summary>
    event Action? Changed;

    IReadOnlyList<User> Users { get; }
    IReadOnlyList<Project> Projects { get; }

    User? FindUser(Guid userId);
    /// <summary>Создаёт пользователя трекера для новой учётной записи (id совпадает с id учётной записи).</summary>
    User RegisterUser(Guid id, string name, string email);

    Project? GetProject(Guid projectId);
    /// <summary>Все задачи, назначенные пользователю, по всем проектам.</summary>
    IReadOnlyList<AssignedTask> GetAssignedTasks(User user);

    Project CreateProject(string name, string description, User owner);
    void AddMember(Guid projectId, User user, User actor);

    TaskItem CreateTask(Guid projectId, string title, string description, TaskPriority priority,
                        User author, User? assignee, DateTime? deadline);
    void UpdateTask(Guid projectId, Guid taskId, string title, string description,
                    TaskPriority priority, DateTime? deadline, User actor);
    void AssignTask(Guid projectId, Guid taskId, User? assignee, User actor);
    void ChangeStatus(Guid projectId, Guid taskId, TaskItemStatus status, User actor);
    void AddComment(Guid projectId, Guid taskId, User author, string text);
}
