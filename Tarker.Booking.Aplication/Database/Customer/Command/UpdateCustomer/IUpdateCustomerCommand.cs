using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Command.UpdateCustomer
{
    public interface IUpdateCustomerCommand
    {
        public Task<UpdateCustomerModel> Execute(UpdateCustomerModel model);
    }
}
