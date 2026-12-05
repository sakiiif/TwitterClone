using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Infrastructure.Persistence.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            // setting primary key
            builder.HasKey(u => u.Id);

            // setting properties with constraints
            builder.Property(u => u.FirstName).HasMaxLength(50).IsRequired();
            builder.Property(u => u.LastName).HasMaxLength(50).IsRequired();
            builder.Property(u => u.Email).HasMaxLength(256).IsRequired();
            builder.Property(u => u.PhoneNumber).HasMaxLength(20);
            builder.Property(u => u.PasswordHash).IsRequired();
            builder.Property(u => u.Username).IsRequired().HasMaxLength(15);
            builder.Property(u => u.Bio).HasMaxLength(160);
            builder.Property(u => u.AvatarUrl).HasMaxLength(200);

            builder.HasMany(u => u.UserRoles).WithOne(ur => ur.User)
                .HasForeignKey(u => u.UserId); //is it required actually as is already setted in the userRole config

            // creating 'index' on email and making it unique
            builder.HasIndex(u => u.Email).IsUnique();
        }
    }
}
