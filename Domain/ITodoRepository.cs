using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public interface ITodoRepository
    {
        public Task<Todo?> GetTodoById(int id);
        public Task<int> CreateTodo(Todo todo);
        public Task<int> UpdateTodo(Todo todo);
        public Task<int> DeleteTodo(Todo todo);
        public Task<List<Todo>> GetTodosByUserId(int userId);
    }
}
