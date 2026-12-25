using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Models;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.HasIndex(u => u.NormalizedUserName).HasDatabaseName("UserNameIndex").IsUnique();
            builder.HasIndex(u => u.NormalizedEmail).HasDatabaseName("EmailIndex").IsUnique();

            builder.HasOne(u => u.User)
                   .WithOne()
                   .HasForeignKey<ApplicationUser>(u => u.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(u => u.Seller)
                   .WithOne()
                   .HasForeignKey<Seller>(s => s.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
