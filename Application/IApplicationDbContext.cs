using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public interface IApplicationDbContext
    {
        DbSet<Topic> Topics { get; }

        DbSet<Relationship> Relationships { get; }

        Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
