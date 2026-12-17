namespace TeamTaskTracker.Models;

/// <summary>Статус задачи (колонки канбан-доски).</summary>
public enum TaskItemStatus
{
    ToDo = 0,
    InProgress = 1,
    Review = 2,
    Done = 3
}

/// <summary>Приоритет задачи.</summary>
public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2
}

/// <summary>Роль пользователя в системе.</summary>
public enum UserRole
{
    Member = 0,
    Manager = 1
}

/// <summary>Методы-расширения для отображения перечислений в интерфейсе.</summary>
public static class DisplayExtensions
{
    public static string ToDisplay(this TaskItemStatus status) => status switch
    {
        TaskItemStatus.ToDo => "К выполнению",
        TaskItemStatus.InProgress => "В работе",
        TaskItemStatus.Review => "На проверке",
        TaskItemStatus.Done => "Готово",
        _ => status.ToString()
    };

    public static string ToCssClass(this TaskItemStatus status) => status switch
    {
        TaskItemStatus.ToDo => "secondary",
        TaskItemStatus.InProgress => "primary",
        TaskItemStatus.Review => "warning",
        TaskItemStatus.Done => "success",
        _ => "secondary"
    };

    public static string ToDisplay(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "Низкий",
        TaskPriority.Medium => "Средний",
        TaskPriority.High => "Высокий",
        _ => priority.ToString()
    };

    public static string ToCssClass(this TaskPriority priority) => priority switch
    {
        TaskPriority.Low => "info",
        TaskPriority.Medium => "warning",
        TaskPriority.High => "danger",
        _ => "secondary"
    };

    public static string ToDisplay(this UserRole role) => role switch
    {
        UserRole.Manager => "Менеджер",
        _ => "Участник"
    };
}
