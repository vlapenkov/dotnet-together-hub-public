using Application;
using Domain.Models;
using Domain.Security;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public class ApplicationDbContext : IdentityDbContext<CustomIdentityUser>, IApplicationDbContext
    {
        public DbSet<Topic> Topics { get; set; }

        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Topic>()
                .Property(topic => topic.Id)
                .HasConversion(
                    id => id.Value,
                    value => TopicId.Of(value)
                );

            modelBuilder.Entity<Topic>()
                .OwnsOne(topic => topic.Location, location =>
                {
                    location.Property(l => l.City).HasColumnName("City");
                    location.Property(l => l.Street).HasColumnName("Street");
                });
        }
    }
}
