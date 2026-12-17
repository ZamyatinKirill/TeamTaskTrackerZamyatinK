using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using TeamTaskTracker.Components;
using TeamTaskTracker.Identity;
using TeamTaskTracker.Services;

var builder = WebApplication.CreateBuilder(args);

// Blazor Server (интерактивные компоненты)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ---------- Авторизация: ASP.NET Core Identity + cookie-вход ----------
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();
builder.Services.AddAuthorization();
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = IdentityConstants.ApplicationScheme;
        options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
    })
    .AddIdentityCookies();

// Хранилище учётных записей — в памяти, один экземпляр на всё приложение (singleton).
builder.Services.AddSingleton<InMemoryUserStore>();
builder.Services.AddSingleton<IUserStore<ApplicationUser>>(sp => sp.GetRequiredService<InMemoryUserStore>());

builder.Services.AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddErrorDescriber<RussianIdentityErrorDescriber>()
    .AddSignInManager();

// ---------- Предметная область ----------
// Данные трекера общие для всей команды (singleton); демо-данные — только в режиме Development.
builder.Services.AddSingleton<ITaskTrackerService>(
    _ => new TaskTrackerService(seedDemoData: builder.Environment.IsDevelopment()));
// «Текущий пользователь» — свой для каждого подключения браузера (scoped).
builder.Services.AddScoped<CurrentUserService>();

var app = builder.Build();

// В режиме разработки создаём учётные записи демо-пользователей (пароль — DemoAccounts.Password).
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var tracker = scope.ServiceProvider.GetRequiredService<ITaskTrackerService>();

    foreach (var member in tracker.Users)
    {
        var account = new ApplicationUser
        {
            Id = member.Id.ToString(), // Id учётной записи = Id пользователя трекера
            UserName = member.Email,
            Email = member.Email,
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(account, DemoAccounts.Password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Не удалось создать демо-аккаунт: " +
                string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}

// Конвейер обработки запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // Значение HSTS по умолчанию — 30 дней. Для рабочей среды см. https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Выход: POST-запрос с проверкой токена защиты от подделки запросов (CSRF); токен лежит в форме в меню.
app.MapPost("/Account/Logout", async (HttpContext http, IAntiforgery antiforgery, SignInManager<ApplicationUser> signInManager) =>
{
    try
    {
        await antiforgery.ValidateRequestAsync(http);
    }
    catch (AntiforgeryValidationException)
    {
        return Results.BadRequest("Недействительный токен защиты запроса. Обновите страницу и повторите.");
    }

    await signInManager.SignOutAsync();
    return Results.LocalRedirect("~/Account/Login");
});

app.Run();
