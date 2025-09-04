using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Booking.Query.GetBookings
{
    public interface IGetBookingsQuery
    {
        Task<List<GetBookingsByDocumentNumberModel>> Execute();
    }
}
