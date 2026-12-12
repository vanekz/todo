using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Todo
{
    public interface ITodoService
    {
        public Task<List<TodoDto>> GetTodos();
        public Task<TodoDto?> GetTodoById(int id);
        public Task<bool> CreateTodo(string name, string text);
        public Task<bool> UpdateTodo(int id, string name, string text);
        public Task<bool> DeleteTodo(int id);
    }
}
