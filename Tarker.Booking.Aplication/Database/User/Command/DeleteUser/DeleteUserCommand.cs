using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.User.Command.DeleteUser
{
 
    public class DeleteUserCommand : IDeleteUserCommand
    {
        private readonly IDatabaseService _databaseService;

        public DeleteUserCommand(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }
        public async Task<bool> Execute(int userId)
        {
            var userEntity = await _databaseService.User.FindAsync(userId);
            if (userEntity != null)
            {
                _databaseService.User.Remove(userEntity);
                await _databaseService.SaveAsync();
                return true;
            }
            return false;
        }
    }
}
