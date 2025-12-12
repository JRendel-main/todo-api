using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using System.Net;
using TodoApp.Application.Shared.Models;
using TodoApp.Application.Todo.TodoLists.Models;
using Commands = TodoApp.Application.Todo.TodoLists.Commands;
using Queries = TodoApp.Application.Todo.TodoLists.Queries;

namespace TodoApp.API.Controllers.Todo
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/todo")]
    public class TodoListsController : BaseController
    {
        [HttpPost]
        [MapToApiVersion("1.0")]
        [Description("Creates a new todo list and return the created todo")]
        [ProducesResponseType(typeof(TodoListModel), (int)HttpStatusCode.Created)]
        public async Task<IActionResult> CreateV1([FromBody] Commands.Create.Command command)
        {
            var result = await Mediator.Send(command);
            return ResponseResult.HandleResponse<TodoListModel>(this, result);
        }

        [HttpGet]
        [MapToApiVersion("1.0")]
        [Description("Retrieves an Todo by its ID")]
        [ProducesResponseType(typeof(TodoListModel), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetById([FromQuery] Queries.GetById.Query query)
        {
            var result = await Mediator.Send(query);
            return ResponseResult.HandleResponse<TodoListModel>(this, result);
        }

        [HttpPut]
        [MapToApiVersion("1.0")]
        [Description("Updates the exsisting Todo and returns the updated Todo")]
        [ProducesResponseType(typeof(TodoListModel), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> Update([FromBody] Commands.Update.Command command)
        {
            var result = await Mediator.Send(command);
            return ResponseResult.HandleResponse<TodoListModel> (this, result);
        }

        [HttpDelete("{id:guid}")]
        [Description("Deletes the Todo Item")]
        [ProducesResponseType(typeof(Guid), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var command = new Commands.Delete.Command { Id = id };

            var result = await Mediator.Send(command);
            return ResponseResult.HandleResponse<Guid>(this, result);
        }

        [HttpGet("mark-done/{id:guid}")]
        [Description("Marking the Todo as Done and returns the Todo Item")]
        [ProducesResponseType(typeof(TodoListModel), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> MarkAsDone([FromRoute] Guid id)
        {
            var command = new Commands.MarkAsDone.Command { Id = id };

            var result = await Mediator.Send(command);
            return ResponseResult.HandleResponse<TodoListModel>(this, result);
        }

        [HttpGet("paged")]
        [MapToApiVersion("1.0")]
        [Description("Retrieves a paginated list of items.")]
        [ProducesResponseType(typeof(PagedResult<TodoListModel>), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> GetPagedResult([FromQuery] Queries.GetPagedResult.Query query)
        {
            var result = await Mediator.Send(query);
            return ResponseResult.HandleResponse<PagedResult<TodoListModel>>(this, result);
        }
    }
}
