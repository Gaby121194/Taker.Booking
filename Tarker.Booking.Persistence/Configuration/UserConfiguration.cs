using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Domain.Entities;

namespace Tarker.Booking.Persistence.Configuration
{
    internal class UserConfiguration
    {
        public UserConfiguration(EntityTypeBuilder<UserEntity> entityBuilder)
        {
            entityBuilder.HasKey(e => e.UserId);
            entityBuilder.Property(e => e.FirstName).IsRequired();
            entityBuilder.Property(e => e.LastName).IsRequired();
            entityBuilder.Property(e => e.Username).IsRequired();
            entityBuilder.Property(e => e.Password).IsRequired();
            entityBuilder.HasMany(e => e.Bookings).WithOne(b => b.User).HasForeignKey(b => b.UserId);
        }
    }
}
