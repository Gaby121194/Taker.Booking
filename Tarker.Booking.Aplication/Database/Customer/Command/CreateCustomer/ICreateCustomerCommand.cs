using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Command.CreateCustomer
{
    public interface ICreateCustomerCommand
    {   public Task<CreateCustomerModel> Execute(CreateCustomerModel model);
    }
}
