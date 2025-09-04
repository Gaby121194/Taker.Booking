using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tarker.Booking.Aplication.Database.User.Queries.GetAllUsers
{
    public class GetAllUserQuery : IGetAllUserQuery
    {
        private readonly Interface.IDatabaseService _databaseService;
        private readonly IMapper _mapper;
        public GetAllUserQuery(Interface.IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }
        public async Task<List<GetAllUserModel>> Execute()
        {
            var users = await _databaseService.User.ToListAsync();
            return _mapper.Map<List<GetAllUserModel>>(users);
        }
    }
}
