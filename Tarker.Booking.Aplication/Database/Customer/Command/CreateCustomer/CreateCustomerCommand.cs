using AutoMapper;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.Customer.Command.CreateCustomer
{
    public class CreateCustomerCommand :ICreateCustomerCommand
    {
        private readonly IDatabaseService _databaseService;

        private readonly IMapper _mapper;

        public CreateCustomerCommand(IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<CreateCustomerModel> Execute(CreateCustomerModel model)
        {
            var customerEntity = _mapper.Map<Domain.Entities.CustomerEntity>(model);
            await _databaseService.Customer.AddAsync(customerEntity);
            await _databaseService.SaveAsync();
            return model;
        }
    }
}
