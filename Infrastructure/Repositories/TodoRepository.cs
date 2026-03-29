using Microsoft.EntityFrameworkCore;
using TodoApi.Domain.Entities;
using TodoApi.Domain.Enums;
using TodoApi.Domain.Interface;
using TodoApi.Infrastructure.Data;

namespace TodoApi.Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _appContext;

        public TodoRepository(AppDbContext appContext)
        {
            _appContext = appContext;
        }
        public async Task Add(TodoItem item)
        {
            await _appContext.TodoItems.AddAsync(item);
        }

        public async Task<bool> Delete(long id)
        {
            var todoItem = await _appContext.TodoItems.FindAsync(id);

            if (todoItem == null)
            {
                return false;
            }

            _appContext.TodoItems.Remove(todoItem);
            return true;
        }

        public async Task<List<TodoItem>> GetAllTodo()
        {
            return await _appContext.TodoItems.ToListAsync();
        }

        public async Task<TodoItem?> GetById(long id)
        {
            return await _appContext.TodoItems.FindAsync(id);
        }

        public Task Update(TodoItem item)
        {
            _appContext.TodoItems.Update(item);

            return Task.CompletedTask;
        }

        public async Task<TodoItem?> GetByStatusAndExpirationDate(TodoStatus status, DateOnly expirationDate)
        {
            return await _appContext.TodoItems
                .Where(t => t.Status == status && t.ExpirationDate == expirationDate)
                .FirstOrDefaultAsync();
        }
    }
}
