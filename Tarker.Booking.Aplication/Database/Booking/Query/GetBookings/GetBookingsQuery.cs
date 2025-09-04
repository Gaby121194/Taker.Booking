using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Booking.Query.GetBookings
{
    public class GetBookingsQuery : IGetBookingsQuery
    {
        private readonly Interface.IDatabaseService _databaseService;

        private readonly IMapper _mapperService;

        public GetBookingsQuery(Interface.IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapperService = mapper;
        }
        public async Task<List<GetBookingsByDocumentNumberModel>> Execute()
        {
            var bookings = await (from booking in _databaseService.Booking
                                  join customer in _databaseService.Customer
                                  on booking.CustomerId equals customer.CustomerId
                                  select new GetBookingsByDocumentNumberModel
                                  {
                                        BookingId = booking.BookingId,
                                        CustomerDocumentNumber = customer.DocumentNumber,
                                        CustomerFullName = customer.FullName,
                                        RegisterDate = booking.RegisterDate,
                                        Type = booking.Type,
                                        Code = booking.Code
                                  }).ToListAsync();
            return bookings;
        }
    }
}
