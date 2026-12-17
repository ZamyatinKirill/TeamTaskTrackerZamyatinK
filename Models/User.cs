namespace TeamTaskTracker.Models;

/// <summary>
/// Пользователь трекера (участник команды или менеджер).
/// Идентификатор совпадает с идентификатором учётной записи ASP.NET Core Identity —
/// так вошедший в систему человек сопоставляется со своим объектом <see cref="User"/>.
/// </summary>
public class User : Entity
{
    public string Name { get; private set; }
    public string Email { get; private set; }
    public UserRole Role { get; private set; }

    public User(string name, string email, UserRole role = UserRole.Member)
        : this(Guid.NewGuid(), name, email, role) { }

    public User(Guid id, string name, string email, UserRole role = UserRole.Member) : base(id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Имя пользователя не может быть пустым.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new DomainException("Некорректный адрес электронной почты.");

        Name = name.Trim();
        Email = email.Trim();
        Role = role;
    }

    public bool IsManager => Role == UserRole.Manager;

    /// <summary>Инициалы для аватара, например «АИ».</summary>
    public string Initials =>
        string.Concat(Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                          .Take(2)
                          .Select(part => char.ToUpper(part[0])));

    public override string ToString() => Name;
}
