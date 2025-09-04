using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Booking.Query.GetBookingsByType
{
    public interface IGetBookingsByTypeQuery
    {
        public Task<List<GetBookingsByTypeModel>> Execute(string bookingType);
    }
}
