using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;

namespace TodoApp.Persistence.Context
{
    public partial class TodoDbContext
    {
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var newEntities = ChangeTracker.Entries()
                .Where(x => x.State == EntityState.Added)
                .Select(x => x.Entity)
                .OfType<BaseEntity<Guid>>();

            foreach (var entity in newEntities)
            {
                entity.CreatedAt = DateTime.UtcNow;
                // TODO: Set CreatedById from current user context
                // entity.CreatedById = GetCurrentUserId();
            }

            var modifiedEntities = ChangeTracker.Entries()
                .Where(x => x.State == EntityState.Modified)
                .Select(x => x.Entity)
                .OfType<BaseEntity<Guid>>();

            foreach (var entity in modifiedEntities)
            {
                entity.LastUpdatedAt = DateTime.UtcNow;
                // TODO: Set LastUpdatedById from current user context
                // entity.LastUpdatedById = GetCurrentUserId();
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

    }
}