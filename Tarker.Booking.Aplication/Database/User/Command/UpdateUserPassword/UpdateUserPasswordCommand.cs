using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.Interface;

namespace Tarker.Booking.Aplication.Database.User.Command.UpdateUserPassword
{
    internal class UpdateUserPasswordCommand : IUpdateUserPasswordCommand
    {
        private readonly IDatabaseService _databaseService;
        public UpdateUserPasswordCommand(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }
        public async Task<bool> Execute(UpdateUserPasswordModel model)
        {
            var entity = _databaseService.User.FirstOrDefault(u => u.UserId == model.UserId);
            if (entity != null)
            {
                entity.Password = model.Password;
                return await _databaseService.SaveAsync();
            }
            return false;
        }
    }
}
