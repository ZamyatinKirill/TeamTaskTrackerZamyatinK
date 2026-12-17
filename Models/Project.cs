using System.Collections.Immutable;

namespace TeamTaskTracker.Models;

/// <summary>Проект команды: участники и набор задач.</summary>
public class Project : Entity
{
    private ImmutableList<User> _members = ImmutableList<User>.Empty;
    private ImmutableList<TaskItem> _tasks = ImmutableList<TaskItem>.Empty;

    public string Name { get; private set; }
    public string Description { get; private set; }
    public User Owner { get; }

    public IReadOnlyList<User> Members => _members;
    public IReadOnlyList<TaskItem> Tasks => _tasks;

    public Project(string name, string description, User owner)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название проекта не может быть пустым.");

        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        Owner = owner ?? throw new ArgumentNullException(nameof(owner));
        _members = _members.Add(owner); // владелец автоматически становится участником
    }

    public bool IsMember(User user) => _members.Any(m => m.Id == user.Id);

    /// <summary>Руководить проектом (добавлять участников) может владелец или менеджер.</summary>
    public bool CanManage(User user) => user.Id == Owner.Id || user.IsManager;

    public void AddMember(User user)
    {
        if (IsMember(user))
            throw new DomainException($"{user.Name} уже участвует в проекте.");
        _members = _members.Add(user);
    }

    public TaskItem CreateTask(string title, string description, TaskPriority priority,
                               User author, User? assignee = null, DateTime? deadline = null)
    {
        if (!IsMember(author))
            throw new DomainException("Создавать задачи могут только участники проекта.");
        if (assignee is not null && !IsMember(assignee))
            throw new DomainException("Исполнитель должен быть участником проекта.");

        var task = new TaskItem(Id, title, description, priority, author, assignee, deadline);
        _tasks = _tasks.Add(task);
        return task;
    }

    public TaskItem? FindTask(Guid taskId) => _tasks.FirstOrDefault(t => t.Id == taskId);

    public IEnumerable<TaskItem> GetTasks(TaskItemStatus status) =>
        _tasks.Where(t => t.Status == status).OrderByDescending(t => t.Priority).ThenBy(t => t.CreatedAt);

    public int CountByStatus(TaskItemStatus status) => _tasks.Count(t => t.Status == status);

    /// <summary>Доля завершённых задач, 0–100.</summary>
    public int ProgressPercent => _tasks.Count == 0 ? 0 : (int)Math.Round(100.0 * CountByStatus(TaskItemStatus.Done) / _tasks.Count);
}
