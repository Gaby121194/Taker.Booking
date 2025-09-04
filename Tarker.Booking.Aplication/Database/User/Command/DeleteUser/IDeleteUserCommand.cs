using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.User.Command.DeleteUser
{
    public interface IDeleteUserCommand
    {
        public Task<bool> Execute(int userId);
    }
}
