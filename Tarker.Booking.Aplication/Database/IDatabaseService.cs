using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Domain.Entities;

namespace Tarker.Booking.Aplication.Interface
{
    public interface IDatabaseService
    {
        DbSet<CustomerEntity> Customer { get; set; }
        DbSet<UserEntity> User { get; set; }
        DbSet<BookingEntity> Booking { get; set; }
        Task<bool> SaveAsync();

    }
}
