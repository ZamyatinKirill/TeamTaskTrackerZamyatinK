using Microsoft.AspNetCore.Identity;

namespace TeamTaskTracker.Identity;

/// <summary>
/// Учётная запись для входа в систему (логин = email, хэш пароля и т. д.).
/// Её <see cref="IdentityUser.Id"/> совпадает с Id объекта <c>Models.User</c> в трекере.
/// </summary>
public class ApplicationUser : IdentityUser
{
}
