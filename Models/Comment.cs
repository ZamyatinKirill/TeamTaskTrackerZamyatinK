namespace TeamTaskTracker.Models;

/// <summary>Комментарий к задаче.</summary>
public class Comment : Entity
{
    public User Author { get; }
    public string Text { get; }

    public Comment(User author, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Комментарий не может быть пустым.");

        Author = author ?? throw new ArgumentNullException(nameof(author));
        Text = text.Trim();
    }
}

/// <summary>Запись в истории изменения статуса задачи (неизменяемая).</summary>
public sealed record StatusChange(TaskItemStatus From, TaskItemStatus To, User ChangedBy, DateTime At);
