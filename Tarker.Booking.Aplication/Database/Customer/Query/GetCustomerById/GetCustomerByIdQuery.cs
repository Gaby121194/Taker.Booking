using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerById
{
    public class GetCustomerByIdQuery : IGetCustomerByIdQuery
    {
        private readonly Interface.IDatabaseService _databaseService;
        private readonly AutoMapper.IMapper _mapper;

        public GetCustomerByIdQuery(Interface.IDatabaseService databaseService, AutoMapper.IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<GetCustomerByIdModel> Execute(int customerId)
        {
            var customerEntity = await _databaseService.Customer.FindAsync(customerId);
            if (customerEntity != null)
            {
                var customerModel = _mapper.Map<GetCustomerByIdModel>(customerEntity);
                return customerModel;
            }
            return null;
        }
    }
}
