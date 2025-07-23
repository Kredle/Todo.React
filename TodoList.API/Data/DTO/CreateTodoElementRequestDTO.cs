namespace TodoList.API.Data.DTO
{
    public class CreateTodoElementRequestDTO
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
