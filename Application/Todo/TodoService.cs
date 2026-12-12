using Application.Auth;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Todo
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _todoRepository;
        private readonly ICurrentUser _currentUser;

        public TodoService(ITodoRepository todoRepository, ICurrentUser currentUser)
        {
            _todoRepository = todoRepository;
            _currentUser = currentUser;
        }

        public async Task<List<TodoDto>> GetTodos()
        {
            List<Domain.Todo> todos = await _todoRepository.GetTodosByUserId(_currentUser.Id);
            return todos.Select(t => new TodoDto(t.todo_id, t.name, t.text, t.created_at)).ToList();
        }

        public async Task<TodoDto?> GetTodoById(int id)
        {
            Domain.Todo? todo = await _todoRepository.GetTodoById(id);
            if (todo == null || todo.user_id != _currentUser.Id) return null;
            return new TodoDto(todo.todo_id, todo.name, todo.text, todo.created_at);
        }

        public async Task<bool> CreateTodo(string name, string text)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;

            Domain.Todo todo = new Domain.Todo(0, name, text ?? string.Empty, DateTime.Now, _currentUser.Id);
            return await _todoRepository.CreateTodo(todo) > 0;
        }

        public async Task<bool> UpdateTodo(int id, string name, string text)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;

            Domain.Todo? todo = await _todoRepository.GetTodoById(id);
            if (todo == null || todo.user_id != _currentUser.Id) return false;

            Domain.Todo updated = todo with { name = name, text = text ?? string.Empty };
            return await _todoRepository.UpdateTodo(updated) > 0;
        }

        public async Task<bool> DeleteTodo(int id)
        {
            Domain.Todo? todo = await _todoRepository.GetTodoById(id);
            if (todo == null || todo.user_id != _currentUser.Id) return false;

            return await _todoRepository.DeleteTodo(todo) > 0;
        }
    }
}
