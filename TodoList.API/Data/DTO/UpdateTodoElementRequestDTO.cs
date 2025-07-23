using TodoList.API.Data.Models;

namespace TodoList.API.Data.DTO
{
    public class UpdateTodoElementRequestDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TodoStatus Status { get; set; }
    }
}
