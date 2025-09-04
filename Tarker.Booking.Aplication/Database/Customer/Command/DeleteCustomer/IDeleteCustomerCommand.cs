using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Command.DeleteCustomer
{
    public interface IDeleteCustomerCommand
    {
        public Task<bool> Execute(int customerId);
    }
}
