using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Shared.Response;
using TodoApp.Domain.Entities.Todo.TodoItem;
using TodoApp.Persistence.Context;
using TodoApp.Application.Todo.TodoLists.Models;
using TodoApp.Application.Shared.Models;

namespace TodoApp.Application.Todo.TodoLists.Queries.GetPagedResult;

public class Query : IRequest<Response>
{
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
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
            var query = _context.TodoItems
                .AsNoTracking();

            var totalTodoItems = await query.CountAsync(cancellationToken);
            var todoItemsToSkip = (request.PageNumber - 1) * request.PageSize;

            if (!string.IsNullOrEmpty(request.Search))
                query = query.Where(x => x.Title.Contains(request.Search) || x.Color.Contains(request.Search));

            var paginatedData = await query
                .OrderBy((x) => x.Id)
                .Skip(todoItemsToSkip)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var response = new PagedResult<TodoListModel>
            {
                Items = _mapper.Map<List<TodoListModel>>(paginatedData) ?? [],
                TotalItems = totalTodoItems,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling((double)totalTodoItems / request.PageSize)
            };

            return new SuccessResponse<PagedResult<TodoListModel>>(response);
        } catch (Exception e)
        {
            return new BadRequestResponse(e.GetBaseException().Message);
        } finally
        {
            await _context.DisposeAsync();
        }
    }
}
