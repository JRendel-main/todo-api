using AutoMapper;
using TodoApp.Application.Todo.TodoLists.Models;
using TodoApp.Domain.Entities.Todo.TodoItem;

namespace TodoApp.Application.Shared.Response;

public class TodoMappingProfile : Profile
{
    public TodoMappingProfile()
    {
        CreateMap<TodoItem, TodoListModel>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            .ForMember(dest => dest.DateDone, opt => opt.MapFrom(src => src.DateDone));
    }
}
