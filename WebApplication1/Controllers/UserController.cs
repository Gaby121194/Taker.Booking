using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerById;
using Tarker.Booking.Aplication.Database.User.Command.CreateUser;
using Tarker.Booking.Aplication.Database.User.Command.DeleteUser;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUser;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUserPassword;
using Tarker.Booking.Aplication.Database.User.Queries.GetAllUsers;
using Tarker.Booking.Aplication.Database.User.Queries.GetUserById;
using Tarker.Booking.Aplication.Database.User.Queries.GetUserByUserNameAndPassword;
using Tarker.Booking.Aplication.Exceptions;
using Tarker.Booking.Aplication.External.ApplicationInsight;
using Tarker.Booking.Aplication.External.GetTokenJwt;
using Tarker.Booking.Aplication.Features;
using Tarker.Booking.Common.Constants;
using Tarker.Booking.Domain.Models;
using Tarker.Booking.Domain.Models.ApplicationInsight;

namespace Tarker.Booking.API.Controllers
{
    [Authorize]
    [Route("api/v1/user")]
    [ApiController]
    [TypeFilter(typeof(ExceptionManager))]
    public class UserController : ControllerBase
    {
        private readonly IApplicationInsightService _applicationInsightService;
        public UserController(IApplicationInsightService applicationInsightService)
        {
            _applicationInsightService = applicationInsightService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateUserModel model, 
            [FromServices] ICreateUserCommand createUserCommand, IValidator<CreateUserModel> validator)
        {
            var validate = await validator.ValidateAsync(model);

            if (!validate.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, validate.Errors));

            }
            var result = await createUserCommand.Execute(model);
            return StatusCode(StatusCodes.Status201Created, ResponseApiService.Response(StatusCodes.Status201Created, result, "User created successfully"));
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateUserModel model,
          [FromServices] IUpdateUserCommand updateUserCommand, IValidator<UpdateUserModel> validator)
        {
            var validate = await validator.ValidateAsync(model);

            if (!validate.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, validate.Errors));

            }

            var result = await updateUserCommand.Execute(model);
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, result, "User updated successfully"));
        }

        [HttpPut("updatePassword")]
        public async Task<IActionResult> UpdatePassword([FromBody] UpdateUserPasswordModel model,
         [FromServices] IUpdateUserPasswordCommand updateUserPasswordCommand, IValidator<UpdateUserPasswordModel> validator)
        {
            var validate = await validator.ValidateAsync(model);

            if (!validate.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, validate.Errors));

            }
            var result = await updateUserPasswordCommand.Execute(model);
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, result, "User password updated successfully"));
        }

        [HttpDelete("delete/{userId}")]
        public async Task<IActionResult> Delete(int userId,
       [FromServices] IDeleteUserCommand deleteUserCommand)
        {
            if (userId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, null, "Invalid userId"));
            }

            
            var result = await deleteUserCommand.Execute(userId);

            if (!result)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "User not found"));
            }

            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, result, "User deleted successfully"));
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll(
         [FromServices] IGetAllUserQuery getAllUserQuery)
        {

            var metric = new ApplicationInsightModel(ApplicationInsightConstants.METRIC_TYPE_API_CALL,
             "getAllUser", EntitiesConstants.USER);

            _applicationInsightService.Execute(metric);

            var result = await getAllUserQuery.Execute();
            if(result == null || !result.Any())
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "No users found"));
            }   
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, result));
        }

        [HttpGet("getUser")]
        public async Task<IActionResult> GetUser([FromQuery] int userId,
        [FromServices] IGetUserByIdQuery getUserByIdQuery)
        {
            var metric = new ApplicationInsightModel(ApplicationInsightConstants.METRIC_TYPE_API_CALL,
                "getUser", EntitiesConstants.USER);

            _applicationInsightService.Execute(metric);

            if (userId <= 0)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, null, "Invalid userId"));
            }

            var result = await getUserByIdQuery.Execute(userId);
            if(result == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "User not found"));
            }
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, result));
        }

        [AllowAnonymous]
        [HttpGet("getByUserNameAndPassword")]
        public async Task<IActionResult> GetByUserNameAndPasswordgetByUserNameAndPassword([FromQuery] string userName, [FromQuery] string password,
        [FromServices] IGetUserByUserNameAndPasswordQuery getUserByUserNameAndPasswordQuery,
        IValidator<(string,string)> validator, IGetTokenJwtService tokenService)
        {
            var metric = new ApplicationInsightModel(ApplicationInsightConstants.METRIC_TYPE_API_CALL,
                "getByUserNameAndPassword", EntitiesConstants.USER);

            _applicationInsightService.Execute(metric);


            var validate = await validator.ValidateAsync((userName, password));

            if (!validate.IsValid)
            {
                return StatusCode(StatusCodes.Status400BadRequest, ResponseApiService.Response(StatusCodes.Status400BadRequest, validate.Errors));

            }

            var result = await getUserByUserNameAndPasswordQuery.Execute(userName, password);

            if (result == null)
            {
                return StatusCode(StatusCodes.Status404NotFound, ResponseApiService.Response(StatusCodes.Status404NotFound, null, "User not found"));
            }

            result.Token = tokenService.Execute(result.UserId.ToString());
            return StatusCode(StatusCodes.Status200OK, ResponseApiService.Response(StatusCodes.Status200OK, result));
        }
    }
}
