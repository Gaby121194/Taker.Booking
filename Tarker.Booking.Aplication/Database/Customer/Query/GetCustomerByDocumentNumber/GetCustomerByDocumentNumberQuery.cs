using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerByDocumentNumber
{
    public class GetCustomerByDocumentNumberQuery : IGetCustomerByDocumentNumberQuery
    {
        private readonly IDatabaseService _databaseService;
        private readonly IMapper _mapper;

        public GetCustomerByDocumentNumberQuery(IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<GetCustomerByDocumentNumberModel> Execute(string documentNumber)
        {
            var customerEntity = await _databaseService.Customer
                .FindAsync(documentNumber);
            if (customerEntity == null)
            {
                return null;
            }
            var customerModel = _mapper.Map<GetCustomerByDocumentNumberModel>(customerEntity);
            return customerModel;
        }
    }
}
