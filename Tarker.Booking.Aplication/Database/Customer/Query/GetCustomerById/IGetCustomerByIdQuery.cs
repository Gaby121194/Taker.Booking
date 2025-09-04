using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerById
{
    public interface IGetCustomerByIdQuery
    {
        public Task<GetCustomerByIdModel> Execute(int customerId);
    }
}
