using Domain.Models;
using Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace Application
{
    public interface IApplicationDbContext
    {
        DbSet<Topic> Topics { get; }

        DbSet<Relationship> Relationships { get; }

        DbSet<CustomIdentityUser> Users { get;  }

        Task<int> SaveChangesAsync(CancellationToken ct);
    }
}
