using TodoList.API.Data.Models;

namespace TodoList.API.Data.DTO
{
    public class TodoElementDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? Deadline { get; set; }
        public TodoStatus Status { get; set; }
    }
}
