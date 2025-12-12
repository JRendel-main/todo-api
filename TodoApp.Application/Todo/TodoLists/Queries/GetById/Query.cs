using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TodoApp.Application.Shared.Response;
using TodoApp.Application.Todo.TodoLists.Models;
using TodoApp.Persistence.Context;

namespace TodoApp.Application.Todo.TodoLists.Queries.GetById
{
    public class Query : IRequest<Response>
    {
        public Guid Id { get; set; }
    }

    public class QueryHandler : IRequestHandler<Query, Response>
    {
        private readonly TodoDbContext _context;
        private readonly IMapper _mapper;

        public QueryHandler(TodoDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<Response> Handle(Query request, CancellationToken cancellationToken)
        {
            try
            {
                var query = await _context.TodoItems
                    .AsNoTracking()
                    .Where(x => x.Id == request.Id)
                    .FirstOrDefaultAsync() ??
                    throw new Exception("Todo List not found");
                var response = _mapper.Map<TodoListModel>(query);

                return new SuccessResponse<TodoListModel>(response);
            } catch (Exception e)
            {
                return new BadRequestResponse(e.GetBaseException().Message);
            } finally
            {
                await _context.DisposeAsync();
            }
        }
    }
}
