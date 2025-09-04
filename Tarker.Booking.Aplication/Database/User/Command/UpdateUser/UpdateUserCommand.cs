
using AutoMapper;
using Tarker.Booking.Aplication.Interface;
using Tarker.Booking.Domain.Entities;

namespace Tarker.Booking.Aplication.Database.User.Command.UpdateUser
{
    public class UpdateUserCommand : IUpdateUserCommand
    {
        private readonly IDatabaseService _databaseService;
        private readonly IMapper _mapper;

        public UpdateUserCommand(IDatabaseService databaseService, IMapper mapper)
        {
            _databaseService = databaseService;
            _mapper = mapper;
        }

        public async Task<UpdateUserModel> Execute(UpdateUserModel model)
        {
            var userEntity = _mapper.Map<UserEntity>(model);
            _databaseService.User.Update(userEntity);
            await _databaseService.SaveAsync();
            return model;
        }
    }
}
