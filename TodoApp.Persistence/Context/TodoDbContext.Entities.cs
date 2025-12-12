using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities.Todo.TodoItem;

namespace TodoApp.Persistence.Context
{
    public partial class TodoDbContext
    {
        public DbSet<TodoItem> TodoItems { get; set; }
    }
}