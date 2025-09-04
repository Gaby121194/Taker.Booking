using AutoMapper;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking
{
    public class CreateBookingCommand : ICreateBookingCommand
    {
        private readonly IDatabaseService _databaseService;

        private readonly IMapper _mapper;

        public CreateBookingCommand(IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }
        public async Task<CreateBookingModel> Execute(CreateBookingModel model)
        {
            var bookingEntity = _mapper.Map<Domain.Entities.BookingEntity>(model);
            await _databaseService.Booking.AddAsync(bookingEntity);
            await _databaseService.SaveAsync();
            return model;
        }
    }
}
