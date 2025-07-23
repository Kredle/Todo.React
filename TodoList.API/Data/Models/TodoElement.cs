namespace TodoList.API.Data.Models
{
    public enum TodoStatus
    {
        Todo,
        InProgress,
        Done
    }

    public class TodoElement
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime? Deadline { get; set; }
        public TodoStatus Status { get; set;  }
    }
}
