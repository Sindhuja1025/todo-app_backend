namespace ToDoListApi.Models
{
    public class TodoItem
    {

        public int Id { get; set; }
        public string TodoText { get; set; } = string.Empty;
        public bool Completed { get; set; } = false;
        public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;
        public string Category { get; set; } = string.Empty;

    }
}
