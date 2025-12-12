using AutoMapper;
using MediatR;
using TodoApp.Application.Shared.Response;
using TodoApp.Persistence.Context;

namespace TodoApp.Application.Todo.TodoLists.Commands.Delete
{
    public class Command : IRequest<Response>
    {
        public required Guid Id { get; set; }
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

                _context.TodoItems.Remove(entity);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new SuccessResponse<Guid>(entity.Id);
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
}
