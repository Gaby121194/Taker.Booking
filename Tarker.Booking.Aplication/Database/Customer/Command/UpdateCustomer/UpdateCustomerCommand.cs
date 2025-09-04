using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.Customer.Command.UpdateCustomer
{
    public class UpdateCustomerCommand : IUpdateCustomerCommand
    {
        private readonly IDatabaseService _databaseService;

        private readonly IMapper _mapper;

        public UpdateCustomerCommand(IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<UpdateCustomerModel> Execute(UpdateCustomerModel model)
        {
            var customerEntity = _mapper.Map<Domain.Entities.CustomerEntity>(model);
            _databaseService.Customer.Update(customerEntity);
            await _databaseService.SaveAsync();
            return model;
        }
    }
}
