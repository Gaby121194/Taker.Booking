using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Booking.Query.GetBookings
{
    public class GetBookingsByDocumentNumberModel
    {
        public int BookingId { get; set; }
        public DateTime RegisterDate { get; set; }

        public string CustomerFullName { get; set; }

        public string CustomerDocumentNumber { get; set; }

        public string Type { get; set; }

        public string Code { get; set; }

    }
}
