using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking
{
    public interface ICreateBookingCommand
    {
        public Task<CreateBookingModel> Execute(CreateBookingModel model);
    }
}
