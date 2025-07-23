using TodoList.API.Data.DTO;
using TodoList.API.Data.Models;

namespace TodoList.API.Repositories
{
    public interface ITodoRepository
    {
        Task<List<TodoElement>> GetAllAsync();
        Task<TodoElement?> GetByIdAsync(int id);
        Task<TodoElement> CreateAsync(CreateTodoElementRequestDTO dto);
        Task<TodoElement?> UpdateAsync(int id, UpdateTodoElementRequestDTO dto);
        Task<TodoElement?> DeleteAsync(int id);

    }
}
