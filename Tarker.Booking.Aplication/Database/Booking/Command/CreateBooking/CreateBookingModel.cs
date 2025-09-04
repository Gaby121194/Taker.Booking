using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking
{
    public class CreateBookingModel
    {
        public DateTime RegisterDate { get; set; }

        public int CustomerId { get; set; }

        public int UserId { get; set; }

        public string Type { get; set; }

        public string Code { get; set; }
    }
}
