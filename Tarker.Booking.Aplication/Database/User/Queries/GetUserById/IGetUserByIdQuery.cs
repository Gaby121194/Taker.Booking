using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.User.Queries.GetUserById
{
    public interface IGetUserByIdQuery
    {
        public Task<GetUserByIdModel> Execute(int userId);
    }
}
