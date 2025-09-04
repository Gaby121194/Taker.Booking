using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.Customer.Command.DeleteCustomer
{
    public class DeleteCustomerCommand : IDeleteCustomerCommand
    {
        private readonly Interface.IDatabaseService _databaseService;
        public DeleteCustomerCommand(Interface.IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }
        public async Task<bool> Execute(int customerId)
        {
            var customerEntity = _databaseService.Customer.Find(customerId);
            if(customerEntity != null)
            {
                _databaseService.Customer.Remove(customerEntity);
                return await _databaseService.SaveAsync();
            }
            return false;
        }
    }
}
