using AutoMapper;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Tarker.Booking.Aplication.Configuration;
using Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookings;
using Tarker.Booking.Aplication.Database.Booking.Query.GetBookingsByType;
using Tarker.Booking.Aplication.Database.Customer.Command.CreateCustomer;
using Tarker.Booking.Aplication.Database.Customer.Command.DeleteCustomer;
using Tarker.Booking.Aplication.Database.Customer.Command.UpdateCustomer;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerByDocumentNumber;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerById;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomers;
using Tarker.Booking.Aplication.Database.User.Command.CreateUser;
using Tarker.Booking.Aplication.Database.User.Command.DeleteUser;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUser;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUserPassword;
using Tarker.Booking.Aplication.Database.User.Queries.GetAllUsers;
using Tarker.Booking.Aplication.Database.User.Queries.GetUserById;
using Tarker.Booking.Aplication.Database.User.Queries.GetUserByUserNameAndPassword;
using Tarker.Booking.Aplication.Validators.Booking;
using Tarker.Booking.Aplication.Validators.Customer;
using Tarker.Booking.Aplication.Validators.User;

namespace Tarker.Booking.Aplication
{
    public static class DependencyInjectionService
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            var mapper = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new MapperProfile());
            }, new LoggerFactory());

            services.AddSingleton(mapper.CreateMapper());

            #region USERS
            services.AddTransient<IUpdateUserCommand, UpdateUserCommand>();
            services.AddTransient<ICreateUserCommand, CreateUserCommand>();
            services.AddTransient<IDeleteUserCommand, DeleteUserCommand>();
            services.AddTransient<IUpdateUserPasswordCommand, UpdateUserPasswordCommand>();
            
            services.AddTransient<IGetAllUserQuery, GetAllUserQuery>();
            services.AddTransient<IGetUserByIdQuery, GetUserByIdQuery>();
            services.AddTransient<IGetUserByUserNameAndPasswordQuery, GetUserByUserNameAndPasswordQuery>();
            #endregion

            #region CUSTOMERS
            services.AddTransient<ICreateCustomerCommand, CreateCustomerCommand>();
            services.AddTransient<IUpdateCustomerCommand, UpdateCustomerCommand>();
            services.AddTransient<IDeleteCustomerCommand, DeleteCustomerCommand>();

            services.AddTransient<IGetCustomersQuery, GetCustomersQuery>();
            services.AddTransient<IGetCustomerByIdQuery, GetCustomerByIdQuery>();
            services.AddTransient<IGetCustomerByDocumentNumberQuery, GetCustomerByDocumentNumberQuery>();
            #endregion

            #region BOOKINGS
            services.AddTransient<ICreateBookingCommand, CreateBookingCommand>();
            services.AddTransient<IGetBookingsQuery, GetBookingsQuery>();
            services.AddTransient<IGetBookingsByTypeQuery, GetBookingsByTypeQuery>();

            services.AddTransient<IGetCustomerByDocumentNumberQuery, GetCustomerByDocumentNumberQuery>();
            #endregion

            #region Validators
            services.AddTransient<IValidator<CreateUserModel>, CreateUserValidator>();
            services.AddTransient<IValidator<UpdateUserModel>, UpdateUserValidator>();
            services.AddTransient<IValidator<UpdateUserPasswordModel>, UpdateUserPasswordValidator>();

            services.AddTransient<IValidator<(string,string)>, GetUserByUserNameAndPasswordValidator>();
            
            services.AddTransient<IValidator<CreateCustomerModel>, CreateCustomerValidator>();
            services.AddTransient<IValidator<UpdateCustomerModel>, UpdateCustomerValidator>();

            services.AddTransient<IValidator<CreateBookingModel>, CreateBookingValidator>();
            #endregion
            // Add your service registrations here
            // services.AddTransient<IMyService, MyService>();
            return services;
        }
    }
}
