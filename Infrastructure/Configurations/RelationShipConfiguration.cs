using Domain.Models;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Configurations;
public class RelationShipConfiguration : IEntityTypeConfiguration<Relationship>
{
    public void Configure(EntityTypeBuilder<Relationship> builder)
    {
        builder.Property(item => item.Id)
            .HasConversion(
                id => id.Value,
                value => RelationshipId.Of(value)
            );

        builder.HasOne(r => r.CurrentTopic)
       .WithMany(t => t.Users)
       .HasForeignKey(r => r.TopicReference);

        builder.HasOne(r => r.CurrentUser)
            .WithMany(t => t.Topics)
            .HasForeignKey(r => r.UserReference);
    }
}
