namespace TeamTaskTracker.Services;

/// <summary>
/// Данные демонстрационных учётных записей. Создаются только в режиме Development
/// (см. Program.cs), чтобы в рабочей среде не было известных паролей.
/// </summary>
public static class DemoAccounts
{
    public const string Password = "Demo123";

    public static readonly Guid AnnaId = Guid.Parse("a1111111-1111-4111-8111-111111111111");
    public static readonly Guid PetrId = Guid.Parse("a2222222-2222-4222-8222-222222222222");
    public static readonly Guid MariaId = Guid.Parse("a3333333-3333-4333-8333-333333333333");
    public static readonly Guid DmitryId = Guid.Parse("a4444444-4444-4444-8444-444444444444");
}
