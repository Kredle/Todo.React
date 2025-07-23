using Microsoft.EntityFrameworkCore;
using TodoList.API.Data;
using TodoList.API.Data.DTO;
using TodoList.API.Data.Models;

namespace TodoList.API.Repositories
{
    public class SqlTodoRepository: ITodoRepository
    {
        private readonly TodoDbContext _dbContext;

        public SqlTodoRepository(TodoDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<TodoElement>> GetAllAsync()
        {
            return await _dbContext.Elements.ToListAsync();
        }

        public async Task<TodoElement?> GetByIdAsync(int id)
        {
            return await _dbContext.Elements.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<TodoElement> CreateAsync(CreateTodoElementRequestDTO dto)
        {
            var element = new TodoElement
            {
                Title = dto.Title,
                Description = dto.Description,
                Deadline = dto.Deadline,
                Status = TodoStatus.Todo
            };

            await _dbContext.AddAsync(element);
            await _dbContext.SaveChangesAsync();

            return element;
        }

        public async Task<TodoElement?> UpdateAsync(int id, UpdateTodoElementRequestDTO dto)
        {
            var element = await _dbContext.Elements.FirstOrDefaultAsync(x => x.Id == id);
            if (element == null) return null;
            
            element.Status = dto.Status;    
            element.Title = dto.Title;
            element.Description = dto.Description;

            await _dbContext.SaveChangesAsync();
            return element;
        }

        public async Task<TodoElement?> DeleteAsync(int id)
        {
            var element = await _dbContext.Elements.FirstOrDefaultAsync(x => x.Id == id);
            if (element == null) return null;

            _dbContext.Elements.Remove(element);
            await _dbContext.SaveChangesAsync();

            return element;
        }

    }
}
