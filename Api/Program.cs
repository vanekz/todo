using Api.Auth;
using Api.Requests;
using Application.Auth;
using Application.Todo;
using Application.User;
using Domain;
using Infrastructure.Mysql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();

string server = builder.Configuration["Database:Server"] ?? "localhost";
string database = builder.Configuration["Database:Name"] ?? "todo_";
string user = builder.Configuration["Database:User"] ?? "root";
string password = builder.Configuration["Database:Password"] ?? "root";

builder.Services.AddScoped<IUserRepository>(_ => new MysqlUserRepository(server, database, user, password));
builder.Services.AddScoped<ITodoRepository>(_ => new MysqlTodoRepository(server, database, user, password));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITodoService, TodoService>();
builder.Services.AddScoped<ICurrentUser, ApiUserContext>();
builder.Services.AddSingleton<JwtTokenService>();

string jwtKey = builder.Configuration["Jwt:Key"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();

app.MapPost("/auth/register", async (RegisterRequest request, IUserRepository users, IUserService userService) =>
{
    if (string.IsNullOrWhiteSpace(request.username) || string.IsNullOrEmpty(request.password))
    {
        return Results.BadRequest("Заполните логин и пароль");
    }

    if (await users.GetUserByUsername(request.username) != null)
    {
        return Results.Conflict("Логин уже занят");
    }

    bool created;
    try
    {
        created = await userService.CreateUser(request.username, request.password, false);
    }
    catch
    {
        created = false;
    }

    return created ? Results.Ok() : Results.BadRequest("Не удалось зарегистрировать пользователя");
});

app.MapPost("/auth/login", async (LoginRequest request, IUserRepository users, JwtTokenService tokens) =>
{
    Domain.User? user = await users.GetUserByUsername(request.username);
    if (user == null || !PasswordHasher.Verify(request.password, user.password_hash))
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new AuthResponse(tokens.Create(user)));
});

var todos = app.MapGroup("/todos").RequireAuthorization();

todos.MapGet("/", async (ITodoService todoService) =>
    Results.Ok(await todoService.GetTodos()));

todos.MapGet("/{id:int}", async (int id, ITodoService todoService) =>
{
    var todo = await todoService.GetTodoById(id);
    return todo == null ? Results.NotFound() : Results.Ok(todo);
});

todos.MapPost("/", async (TodoRequest request, ITodoService todoService) =>
{
    bool created = await todoService.CreateTodo(request.name, request.text);
    return created ? Results.Ok() : Results.BadRequest("Введите название задачи");
});

todos.MapPut("/{id:int}", async (int id, TodoRequest request, ITodoService todoService) =>
{
    bool updated = await todoService.UpdateTodo(id, request.name, request.text);
    return updated ? Results.NoContent() : Results.NotFound();
});

todos.MapDelete("/{id:int}", async (int id, ITodoService todoService) =>
{
    bool deleted = await todoService.DeleteTodo(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

var users = app.MapGroup("/users").RequireAuthorization(policy => policy.RequireRole("Admin"));

users.MapGet("/", async (IUserService userService) =>
    Results.Ok(await userService.GetUsers()));

users.MapGet("/{id:int}", async (int id, IUserService userService) =>
{
    var user = await userService.GetUserById(id);
    return user == null ? Results.NotFound() : Results.Ok(user);
});

users.MapPost("/", async (CreateUserRequest request, IUserService userService) =>
{
    if (string.IsNullOrWhiteSpace(request.username) || string.IsNullOrEmpty(request.password))
    {
        return Results.BadRequest("Заполните логин и пароль");
    }

    bool created;
    try
    {
        created = await userService.CreateUser(request.username, request.password, request.isAdmin);
    }
    catch
    {
        created = false;
    }

    return created ? Results.Ok() : Results.BadRequest("Не удалось создать пользователя");
});

users.MapPut("/{id:int}", async (int id, UpdateUserRequest request, IUserService userService) =>
{
    bool updated = await userService.UpdateUser(id, request.username, request.password, request.isAdmin);
    return updated ? Results.NoContent() : Results.NotFound();
});

users.MapDelete("/{id:int}", async (int id, IUserService userService) =>
{
    bool deleted = await userService.DeleteUser(id);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();
