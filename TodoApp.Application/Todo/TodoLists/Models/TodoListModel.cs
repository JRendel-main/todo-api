namespace TodoApp.Application.Todo.TodoLists.Models;

public class TodoListModel {

    public Guid Id { get; set; }
    public string Title { get; set; }
    public string? Color { get; set; } = "#14421";
    public bool isDone { get; set; }
    public DateTime? DateDone { get; set; }

}
