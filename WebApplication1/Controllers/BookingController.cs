using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookingByDocumentNumber;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookings;
using Tarker.Booking.Aplication.Exceptions;
using Tarker.Booking.Aplication.External.ApplicationInsight;
using Tarker.Booking.Aplication.Features;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookingsByType;
using Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking;

namespace Tarker.Booking.API.Controllers
{
    [Authorize]
    [Route("api/v1/booking")]
    [ApiController]
    [TypeFilter(typeof(ExceptionManager))]
    public class BookingController : ControllerBase
    {
        private readonly IApplicationInsightService _applicationInsightService;
        public BookingController(IApplicationInsightService applicationInsightService)
        {
            _applicationInsightService = applicationInsightService;
        }

        [HttpGet("getBookings")]
        public async Task<IActionResult> GetBookings([FromServices] IGetBookingsQuery query)
        {
            var bookings = await query.Execute();

            if (bookings == null || bookings.Count == 0)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No bookings found"));

            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status404NotFound, bookings, "Bookings")); ;
        }

        [HttpGet("getBookingsByType")]
        public async Task<IActionResult> GetbookingsById([FromQuery] string type, [FromServices] IGetBookingsByTypeQuery query)
        {
            var booking = await query.Execute(type);

            if (booking == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No booking found"));

            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status404NotFound, booking, "Booking")); ;
        }

        [HttpGet("getBookingsByDocument")]
        public async Task<IActionResult> GetBookingsByDocument(
            [FromQuery] string document, 
            [FromServices] IGetBookingsByDocumentNumberQuery query)
        {
            var booking = await query.Execute(document);

            if (booking == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No booking found"));

            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status404NotFound, booking, "bookings")); ;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] CreateBookingModel booking, 
            [FromServices] ICreateBookingCommand command,
            [FromServices] IValidator<CreateBookingModel> validator)
        {
            var valid = await validator.ValidateAsync(booking);

            if (!valid.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, valid.Errors, "Validation Errors"));
            }

            await command.Execute(booking);

            return StatusCode(StatusCodes.Status201Created, ResponseApiService.Response(StatusCodes.Status201Created, booking, "booking Created")); ;
        }



    }
}
