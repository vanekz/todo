using Application.Auth;
using Application.Todo;
using Application.User;
using Domain;
using Infrastructure.Mysql;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Security.Claims;
using Web.Auth;
using Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
    });
builder.Services.AddAuthorization();

string server = builder.Configuration["Database:Server"] ?? "localhost";
string database = builder.Configuration["Database:Name"] ?? "todo_";
string user = builder.Configuration["Database:User"] ?? "root";
string password = builder.Configuration["Database:Password"] ?? "root";

builder.Services.AddScoped<IUserRepository>(_ => new MysqlUserRepository(server, database, user, password));
builder.Services.AddScoped<ITodoRepository>(_ => new MysqlTodoRepository(server, database, user, password));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<WebUserContext>();
builder.Services.AddScoped<ICurrentUser>(sp => sp.GetRequiredService<WebUserContext>());
builder.Services.AddScoped<CircuitHandler, UserCircuitHandler>();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();

app.MapPost("/auth/login", async (HttpContext context, IUserRepository users) =>
{
    var form = await context.Request.ReadFormAsync();
    string username = form["username"].ToString().Trim();
    string password = form["password"].ToString();

    var user = await users.GetUserByUsername(username);
    if (user == null || !PasswordHasher.Verify(password, user.password_hash))
    {
        return Results.Redirect("/login?error=" + Uri.EscapeDataString("Неверный логин/пароль"));
    }

    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, user.user_id.ToString()),
        new(ClaimTypes.Name, user.username)
    };

    if (user.is_admin)
    {
        claims.Add(new Claim(ClaimTypes.Role, "Admin"));
    }

    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    return Results.Redirect("/todos");
});

app.MapPost("/auth/logout", async (HttpContext context) =>
{
    await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Redirect("/login");
});

app.MapPost("/auth/register", async (HttpContext context, IUserService userService) =>
{
    var form = await context.Request.ReadFormAsync();
    string username = form["username"].ToString().Trim();
    string password = form["password"].ToString();
    string confirm = form["confirm"].ToString();

    if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
    {
        return Results.Redirect("/register?error=" + Uri.EscapeDataString("Заполните логин и пароль"));
    }

    if (password != confirm)
    {
        return Results.Redirect("/register?error=" + Uri.EscapeDataString("Пароли не совпадают"));
    }

    bool created;
    try
    {
        created = await userService.CreateUser(username, password, false);
    }
    catch
    {
        created = false;
    }

    if (!created)
    {
        return Results.Redirect("/register?error=" + Uri.EscapeDataString("Не удалось зарегистрировать пользователя"));
    }

    return Results.Redirect("/login");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
