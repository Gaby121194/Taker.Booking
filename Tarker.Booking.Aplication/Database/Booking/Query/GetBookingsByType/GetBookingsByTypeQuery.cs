using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookings;

namespace Tarker.Booking.Aplication.Database.Booking.Query.GetBookingsByType
{
    public class GetBookingsByTypeQuery : IGetBookingsByTypeQuery
    {
        private readonly Interface.IDatabaseService _databaseService;

        private readonly IMapper _mapper;

        public GetBookingsByTypeQuery(Interface.IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }
        public async Task<List<GetBookingsByTypeModel>> Execute(string bookingType)
        {

            var bookings = await (from booking in _databaseService.Booking
                                 join customer in _databaseService.Customer
                                 on booking.CustomerId equals customer.CustomerId
                                 where booking.Type == bookingType
                                  select new GetBookingsByTypeModel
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
