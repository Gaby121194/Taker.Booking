using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.User.Queries.GetUserById
{
    public class GetUserByIdQuery : IGetUserByIdQuery
    { 
        private readonly IDatabaseService _databaseService;
        private readonly IMapper _mapper;
        public GetUserByIdQuery(IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<GetUserByIdModel> Execute(int userId)
        {
            var userEntity = await _databaseService.User.FindAsync(userId);
            if (userEntity == null) return null;
            return _mapper.Map<GetUserByIdModel>(userEntity);
        }
    }
}
