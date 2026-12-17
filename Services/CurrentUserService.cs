using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using TeamTaskTracker.Models;

namespace TeamTaskTracker.Services;

/// <summary>
/// Определяет, какой пользователь трекера сейчас вошёл в систему: берёт Id учётной записи
/// из данных аутентификации и находит объект <see cref="User"/> с тем же Id.
/// Регистрируется как scoped-сервис (один экземпляр на подключение браузера).
/// </summary>
public sealed class CurrentUserService : IDisposable
{
    private readonly AuthenticationStateProvider _authProvider;
    private readonly ITaskTrackerService _tracker;
    private User? _user;

    public CurrentUserService(AuthenticationStateProvider authProvider, ITaskTrackerService tracker)
    {
        _authProvider = authProvider;
        _tracker = tracker;
        _authProvider.AuthenticationStateChanged += OnAuthenticationStateChanged;
    }

    /// <summary>Текущий пользователь или null, если не вошёл (после <see cref="EnsureLoadedAsync"/>).</summary>
    public User? Current => _user;

    /// <summary>Загружает текущего пользователя (результат запоминается). Возвращает null, если вход не выполнен.</summary>
    public async Task<User?> EnsureLoadedAsync()
    {
        if (_user is not null)
            return _user;

        var state = await _authProvider.GetAuthenticationStateAsync();
        var idClaim = state.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(idClaim, out var id))
            _user = _tracker.FindUser(id);

        return _user;
    }

    private void OnAuthenticationStateChanged(Task<AuthenticationState> _) => _user = null;

    public void Dispose() => _authProvider.AuthenticationStateChanged -= OnAuthenticationStateChanged;
}
