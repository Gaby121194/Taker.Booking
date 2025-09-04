using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tarker.Booking.Aplication.Exceptions;
using Tarker.Booking.Aplication.External.SendGridEmail;
using Tarker.Booking.Aplication.Features;
using Tarker.Booking.Domain.Models.SendGripEmail;

namespace Tarker.Booking.API.Controllers
{
    [Route("api/v1/notification")]
    [ApiController]
    [TypeFilter(typeof(ExceptionManager))]
    public class NotificationController : ControllerBase
    {
        [HttpPost("create")]
        public async Task<IActionResult> CreateNotification([FromBody] SendGridEmailRequestModel model,
            [FromServices] ISendGridEmailService sendGridEmailService)
        {
            // Implementation for creating a notification
            var data = await sendGridEmailService.Execute(model);

            if(!data)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ResponseApiService.Response(StatusCodes.Status500InternalServerError));
            }

            return StatusCode(StatusCodes.Status200OK, "Notification sent successfully");
        }
    }
}
