

namespace Tarker.Booking.Aplication.Database.User.Command.UpdateUser
{
    public interface IUpdateUserCommand
    {
        public Task<UpdateUserModel> Execute(UpdateUserModel model);
    }
}
