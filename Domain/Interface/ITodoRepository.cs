using TodoApi.Domain.Entities;
using TodoApi.Domain.Enums;

namespace TodoApi.Domain.Interface
{
    public interface ITodoRepository
    {
        Task<List<TodoItem>> GetAllTodo();
        Task<TodoItem?> GetById(long id);
        Task Add(TodoItem item);
        Task Update(TodoItem item);
        Task<bool> Delete(long id);
        Task<TodoItem?> GetByStatusAndExpirationDate(TodoStatus status, DateOnly expirationDate);
    }
}
