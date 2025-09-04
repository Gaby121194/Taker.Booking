using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.User.Queries.GetUserByUserNameAndPassword
{
    public class GetUserByUserNameAndPasswordQuery : IGetUserByUserNameAndPasswordQuery
    { 
        private readonly Interface.IDatabaseService _databaseService;
        private readonly IMapper _mapper;

        public GetUserByUserNameAndPasswordQuery(Interface.IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<GetUserByUserNameAndPasswordModel?> Execute(string userName, string password)
        {
            var userEntity = _databaseService.User.FirstOrDefault(u => u.Username == userName && u.Password == password);
            if (userEntity != null)
            {
                return _mapper.Map<GetUserByUserNameAndPasswordModel>(userEntity);
            }
            return null;
        }
    }
}
