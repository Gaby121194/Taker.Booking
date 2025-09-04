
using AutoMapper;
using Tarker.Booking.Aplication.Interface;
using Tarker.Booking.Domain.Entities;

namespace Tarker.Booking.Aplication.Database.User.Command.CreateUser
{
    public class CreateUserCommand : ICreateUserCommand
    {
        private readonly Interface.IDatabaseService _databaseService;
        private readonly IMapper _mapper;

        public CreateUserCommand(Interface.IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<CreateUserModel> Execute(CreateUserModel model)
        {
            var userEntity = _mapper.Map<UserEntity>(model);
            await _databaseService.User.AddAsync(userEntity);
            await _databaseService.SaveAsync();
            return model;
        }
    }
}
