using System.Collections.Immutable;

namespace TeamTaskTracker.Models;

/// <summary>
/// Задача проекта. Статус можно менять только через <see cref="ChangeStatus"/>,
/// что обеспечивает инкапсуляцию и ведение истории изменений.
/// Коллекции неизменяемые и заменяются целиком, поэтому безопасно читаются
/// из нескольких потоков (несколько пользователей Blazor Server одновременно).
/// </summary>
public class TaskItem : Entity
{
    private ImmutableList<Comment> _comments = ImmutableList<Comment>.Empty;
    private ImmutableList<StatusChange> _history = ImmutableList<StatusChange>.Empty;

    public Guid ProjectId { get; }
    public User Author { get; }

    public string Title { get; private set; }
    public string Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateTime? Deadline { get; private set; }
    public TaskItemStatus Status { get; private set; } = TaskItemStatus.ToDo;
    public User? Assignee { get; private set; }

    public IReadOnlyList<Comment> Comments => _comments;
    public IReadOnlyList<StatusChange> History => _history;

    public TaskItem(Guid projectId, string title, string description,
                    TaskPriority priority, User author, User? assignee = null, DateTime? deadline = null)
    {
        ProjectId = projectId;
        Author = author ?? throw new ArgumentNullException(nameof(author));
        Title = ValidateTitle(title);
        Description = description?.Trim() ?? string.Empty;
        Priority = priority;
        Assignee = assignee;
        Deadline = deadline;
    }

    /// <summary>Задача просрочена, если срок прошёл, а она не завершена.</summary>
    public bool IsOverdue => Deadline.HasValue && Status != TaskItemStatus.Done && Deadline.Value.Date < DateTime.Today;

    public void Update(string title, string description, TaskPriority priority, DateTime? deadline)
    {
        Title = ValidateTitle(title);
        Description = description?.Trim() ?? string.Empty;
        Priority = priority;
        Deadline = deadline;
    }

    public void AssignTo(User? user) => Assignee = user;

    /// <summary>Меняет статус и записывает изменение в историю. Возвращает false, если статус не изменился.</summary>
    public bool ChangeStatus(TaskItemStatus newStatus, User changedBy)
    {
        if (newStatus == Status)
            return false;

        _history = _history.Add(new StatusChange(Status, newStatus, changedBy, DateTime.Now));
        Status = newStatus;
        return true;
    }

    public Comment AddComment(User author, string text)
    {
        var comment = new Comment(author, text);
        _comments = _comments.Add(comment);
        return comment;
    }

    private static string ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Название задачи не может быть пустым.");
        return title.Trim();
    }
}
