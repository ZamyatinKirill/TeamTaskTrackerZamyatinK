namespace TeamTaskTracker.Models;

/// <summary>
/// Базовый класс для всех сущностей предметной области (наследование).
/// Каждая сущность имеет уникальный идентификатор и время создания.
/// </summary>
public abstract class Entity
{
    protected Entity() : this(Guid.NewGuid()) { }

    /// <summary>Позволяет задать идентификатор явно (например, чтобы связать пользователя с учётной записью).</summary>
    protected Entity(Guid id)
    {
        Id = id;
        CreatedAt = DateTime.Now;
    }

    public Guid Id { get; }
    public DateTime CreatedAt { get; }
}

/// <summary>Ошибка нарушения бизнес-правил (например, нельзя комментировать чужой проект).</summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
