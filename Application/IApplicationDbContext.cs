using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public interface IApplicationDbContext
    {
        DbSet<Topic> Topics { get; }

        Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
