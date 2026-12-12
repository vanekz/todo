namespace Api.Requests
{
    public record RegisterRequest(string username, string password);
    public record LoginRequest(string username, string password);
    public record AuthResponse(string token);

    public record TodoRequest(string name, string text);

    public record CreateUserRequest(string username, string password, bool isAdmin);
    public record UpdateUserRequest(string username, string? password, bool isAdmin);
}
