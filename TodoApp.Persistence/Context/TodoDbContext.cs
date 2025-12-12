
using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities.Todo.TodoItem;

namespace TodoApp.Persistence.Context
{
    public partial class TodoDbContext : DbContext
    {
        public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure TodoItem entity
            builder.Entity<TodoItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Color).HasMaxLength(50);
                entity.Property(e => e.CreatedAt).IsRequired();
            });
        }
    }
}