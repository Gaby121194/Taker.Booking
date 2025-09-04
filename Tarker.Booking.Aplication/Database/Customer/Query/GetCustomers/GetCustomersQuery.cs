using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Query.GetCustomers
{
    public class GetCustomersQuery : IGetCustomersQuery
    {
        private readonly Interface.IDatabaseService _databaseService;
        private readonly AutoMapper.IMapper _mapper;

        public GetCustomersQuery(Interface.IDatabaseService databaseService, AutoMapper.IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<List<GetCustomersModel>> Execute()
        {
            var customerEntities = await Task.FromResult(_databaseService.Customer.ToList());
            return _mapper.Map<List<GetCustomersModel>>(customerEntities);
        }
    }
}
