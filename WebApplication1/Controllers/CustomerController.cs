using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookingByDocumentNumber;
using Tarker.Booking.Aplication.Database.Customer.Command.CreateCustomer;
using Tarker.Booking.Aplication.Database.Customer.Command.DeleteCustomer;
using Tarker.Booking.Aplication.Database.Customer.Command.UpdateCustomer;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerById;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomers;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUserPassword;
using Tarker.Booking.Aplication.Exceptions;
using Tarker.Booking.Aplication.External.ApplicationInsight;
using Tarker.Booking.Aplication.Features;
using Tarker.Booking.Aplication.Validators.Customer;

namespace Tarker.Booking.API.Controllers
{
    [Authorize]
    [Route("api/v1/customer")]
    [ApiController]
    [TypeFilter(typeof(ExceptionManager))]
    public class CustomerController : ControllerBase
    {
        private readonly IApplicationInsightService _applicationInsightService;
        public CustomerController(IApplicationInsightService applicationInsightService)
        {
            _applicationInsightService = applicationInsightService;
        }

        [HttpGet("getCustomers")]
        public async Task<IActionResult> GetCustomers([FromServices] IGetCustomersQuery getCustomers)
        {
            var customers = await getCustomers.Execute();

            if (customers == null || customers.Count == 0)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No customers found"));

            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status404NotFound, customers, "Customers"));;
        }

        [HttpGet("getCustomersById")]
        public async Task<IActionResult> GetCustomersById([FromQuery] int customerId,[FromServices] IGetCustomerByIdQuery query)
        {
            var customer = await query.Execute(customerId);

            if (customer == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No customer found"));

            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status404NotFound, customer, "Customers")); ;
        }

        [HttpGet("getCustomersByDocument")]
        public async Task<IActionResult> GetCustomersByDocument([FromQuery] string document, [FromServices] IGetBookingsByDocumentNumberQuery query)
        {
            var customer = await query.Execute(document);

            if (customer == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No customer found"));

            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status404NotFound, customer, "Customers")); ;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateCustomer([FromBody] CreateCustomerModel customer,
            [FromServices] ICreateCustomerCommand command, [FromServices] IValidator<CreateCustomerModel> validator)
        {
            var valid = await validator.ValidateAsync(customer);

            if (!valid.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, valid.Errors, "Validation Errors"));
            }

            await command.Execute(customer);

            return StatusCode(StatusCodes.Status201Created, ResponseApiService.Response(StatusCodes.Status201Created, customer, "Customer Created")); ;
        }

        [HttpPut("update")]
        public async Task<IActionResult> UpdateCustomer([FromBody] UpdateCustomerModel customer,
            [FromServices] IUpdateCustomerCommand command, [FromServices] IValidator<UpdateCustomerModel> validator)
        {
            var valid = await validator.ValidateAsync(customer);

            if (!valid.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, valid.Errors, "Validation Errors"));
            }

            await command.Execute(customer);

            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, customer, "Customer Updatedd")); ;
        }

        [HttpDelete("delete/{customerId}")]
        public async Task<IActionResult> DeleteCustomer(int customerId, [FromServices] IDeleteCustomerCommand command)
        {

            if (customerId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, null, "Customer Id can't be 0 or less"));
            }

            var succes = await command.Execute(customerId);
            if(!succes)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "Customer not found"));
            }

            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, null, "Customer Deleted")); ;
        }
    }
}
