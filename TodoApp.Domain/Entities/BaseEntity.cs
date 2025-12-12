namespace TodoApp.Domain.Entities;

public abstract class BaseEntity<T> where T : struct {
        public T Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public Guid CreatedById { get; set; }
        public DateTime? LastUpdatedAt { get; set; }
        public Guid LastUpdatedById { get; set; }
}