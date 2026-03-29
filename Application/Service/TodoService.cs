using TodoApi.Domain.Entities;
using TodoApi.Domain.Enums;
using TodoApi.Domain.Interface;

namespace TodoApi.Application.Service
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public TodoService(ITodoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task Add(TodoItem item)
        {
            await _repository.Add(item);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<bool> Delete(long id)
        {
            var result = await _repository.Delete(id);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }
            return result;
        }

        public async Task<List<TodoItem>> GetAllTodo()
        {
            return await _repository.GetAllTodo();
        }

        public async Task<TodoItem?> GetById(long id)
        {
            return await _repository.GetById(id);
        }

        public async Task Update(TodoItem item)
        {
            await _repository.Update(item);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<TodoItem?> GetByStatusAndExpirationDate(TodoStatus status, DateOnly expirationDate)
        {
            return await _repository.GetByStatusAndExpirationDate(status, expirationDate);
        }
    }
}
