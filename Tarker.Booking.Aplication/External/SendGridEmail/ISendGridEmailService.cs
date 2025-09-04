namespace Tarker.Booking.Aplication.External.SendGridEmail
{
    public interface ISendGridEmailService
    {

        Task<bool> Execute(Domain.Models.SendGripEmail.SendGridEmailRequestModel model);
    }
}
