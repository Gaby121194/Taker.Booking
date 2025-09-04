

namespace Tarker.Booking.Aplication.Database.User.Command.CreateUser
{
    public interface ICreateUserCommand
    {
        public Task<CreateUserModel> Execute(CreateUserModel model);
    }
}
