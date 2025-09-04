using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Domain.Entities;

namespace Tarker.Booking.Persistence.Configuration
{
    internal class BookingConfiguration
    {
        public BookingConfiguration(EntityTypeBuilder<BookingEntity> entityBuilder)
        {
            entityBuilder.HasKey(e => e.BookingId);
            entityBuilder.Property(e => e.RegisterDate).IsRequired();
            entityBuilder.Property(e => e.Code).IsRequired();
            entityBuilder.Property(e => e.Type).IsRequired();
            entityBuilder.Property(e => e.UserId).IsRequired();
            entityBuilder.Property(e => e.CustomerId).IsRequired();

            entityBuilder.HasOne(e => e.Customer).WithMany(c => c.Bookings).HasForeignKey(e => e.CustomerId);
            entityBuilder.HasOne(e => e.User).WithMany(u => u.Bookings).HasForeignKey(e => e.UserId);

        }
    }
}
