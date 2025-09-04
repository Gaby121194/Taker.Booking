using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.User.Command.UpdateUserPassword
{
    public interface IUpdateUserPasswordCommand
    {
        public Task<bool> Execute(UpdateUserPasswordModel model);
    }
}
