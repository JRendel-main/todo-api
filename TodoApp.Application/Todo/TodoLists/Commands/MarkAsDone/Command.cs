using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.Application.Shared.Response;
using TodoApp.Application.Todo.TodoLists.Models;
using TodoApp.Domain.Entities.Todo.TodoItem;
using TodoApp.Persistence.Context;

namespace TodoApp.Application.Todo.TodoLists.Commands.MarkAsDone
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
                var entity = await _context.TodoItems
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

                if (entity is null)
                    return new BadRequestResponse("Todo is not found");

                if (entity.isDone == true)
                    return new BadRequestResponse("Todo Item is already marked as done!");

                entity.isDone = true;
                entity.DateDone = DateTime.UtcNow;

                _context.TodoItems.Update(entity);
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var response = _mapper.Map<TodoListModel>(entity);

                return new SuccessResponse<TodoListModel>(response);
            } catch (Exception e)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new BadRequestResponse(e.GetBaseException().Message);
            }
        }
    }
}
