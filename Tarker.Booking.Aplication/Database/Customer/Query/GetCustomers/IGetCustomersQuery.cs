using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Query.GetCustomers
{
    public interface IGetCustomersQuery
    {
        public Task<List<GetCustomersModel>> Execute();
    }
}
