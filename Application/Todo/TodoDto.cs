using System;

namespace Application.Todo
{
    public record TodoDto(int todo_id, string name, string text, DateTime created_at);
}
