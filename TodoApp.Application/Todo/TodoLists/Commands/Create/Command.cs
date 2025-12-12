using AutoMapper;
using MediatR;
using TodoApp.Application.Shared.Response;
using TodoApp.Persistence.Context;
using TodoApp.Domain.Entities.Todo;
using TodoApp.Domain.Entities.Todo.TodoItem;
using TodoApp.Application.Todo.TodoLists.Models;

namespace TodoApp.Application.Todo.TodoLists.Commands.Create;

public class Command : IRequest<Response> {
    public required string Title { get; set; }
    public bool isDone { get; set; }
    public string? Color { get; set; } = "#14421";
    public DateTime? DateDone { get; set; }

}

public class CommandHandler : IRequestHandler<Command, Response>
{
    private readonly TodoDbContext _context;
    private readonly IMapper _mapper;

    public CommandHandler(TodoDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<Response> Handle(Command request, CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var entity = new TodoItem
            {
                Title = request.Title,
                Color = request.Color,
                isDone = false
            };
            await _context.TodoItems.AddAsync(entity, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            var response = _mapper.Map<TodoListModel>(entity);

            return new SuccessResponse<TodoListModel>(response);
        } catch (Exception e)
        {
            await transaction.RollbackAsync(cancellationToken);
            return new BadRequestResponse(e.GetBaseException().Message);
        } finally
        {
            await _context.DisposeAsync();
        }
    }
}