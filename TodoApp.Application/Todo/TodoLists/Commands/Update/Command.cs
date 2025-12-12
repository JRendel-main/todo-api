using AutoMapper;
using MediatR;
using TodoApp.Application.Shared.Response;
using TodoApp.Application.Todo.TodoLists.Models;
using TodoApp.Persistence.Context;

namespace TodoApp.Application.Todo.TodoLists.Commands.Update
{
    public class Command : IRequest<Response>
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string? Color { get; set; } = string.Empty;
        public bool isDone { get; set; }
        public DateTime DateDone { get; set; }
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
                var entity = await _context.TodoItems.FindAsync(request.Id, cancellationToken);

                if (entity is null)
                    return new BadRequestResponse("Todo not found");

                entity.Title = request.Title;
                entity.Color = request.Color;
                entity.isDone = request.isDone;
                entity.DateDone = request.DateDone;

                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var response = _mapper.Map<TodoListModel>(entity);
                return new SuccessResponse<TodoListModel>(response);
            } catch(Exception e)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new BadRequestResponse(e.GetBaseException().Message);
            } finally
            {
                await _context.DisposeAsync();
            }
        }
    }
}
