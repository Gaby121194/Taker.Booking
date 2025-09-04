using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookingsByDocumentNumber;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookingsByType;

namespace Tarker.Booking.Aplication.Database.Booking.Query.GetBookingByDocumentNumber
{
    public class GetBookingsByDocumentNumberQuery : IGetBookingsByDocumentNumberQuery
    {
        private readonly Interface.IDatabaseService _databaseService;

        public GetBookingsByDocumentNumberQuery(Interface.IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }
        public async Task<List<GetBookingsByDocumentNumberModel>> Execute(string documentNumber)
        {
            var bookings = await(from booking in _databaseService.Booking
                                 join customer in _databaseService.Customer
                                 on booking.CustomerId equals customer.CustomerId
                                 where customer.DocumentNumber == documentNumber
                                 select new GetBookingsByDocumentNumberModel
                                 {
                                     BookingId = booking.BookingId,
                                     RegisterDate = booking.RegisterDate,
                                     Type = booking.Type,
                                     Code = booking.Code
                                 }).ToListAsync();
            return bookings;
        }
    }
}
