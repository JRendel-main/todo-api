namespace TodoApp.Domain.Entities.Todo.TodoItem;

public class TodoItem : BaseEntity<Guid> {
    public string Title { get; set; } = null!;
    public bool isDone { get; set; }
    public string? Color { get; set; }
    public DateTime DateDone { get; set; }
}