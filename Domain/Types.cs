namespace Domain
{
    public record User(int user_id, string username, string password_hash, bool is_admin);
    public record Todo(int todo_id, string name, string text, DateTime created_at, int user_id);
}
