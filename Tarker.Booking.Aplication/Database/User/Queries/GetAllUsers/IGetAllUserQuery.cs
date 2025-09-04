using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.User.Queries.GetAllUsers
{
    public interface IGetAllUserQuery
    {
        public Task<List<GetAllUserModel>> Execute();
    }
}
