using AutoMapper;
using Tarker.Booking.Aplication.Database.Booking.Command.CreateBooking;
using Tarker.Booking.Aplication.Database.Customer.Command.CreateCustomer;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerByDocumentNumber;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomerById;
using Tarker.Booking.Aplication.Database.Customer.Query.GetCustomers;
using Tarker.Booking.Aplication.Database.User.Command.CreateUser;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUser;
using Tarker.Booking.Aplication.Database.User.Command.UpdateUserPassword;
using Tarker.Booking.Aplication.Database.User.Queries.GetAllUsers;
using Tarker.Booking.Aplication.Database.User.Queries.GetUserById;
using Tarker.Booking.Aplication.Database.User.Queries.GetUserByUserNameAndPassword;
using Tarker.Booking.Domain.Entities;

namespace Tarker.Booking.Aplication.Configuration
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
             CreateMap<UserEntity, CreateUserModel>().ReverseMap();
            CreateMap<UserEntity, UpdateUserModel>().ReverseMap();
            CreateMap<UserEntity, UpdateUserPasswordModel>().ReverseMap();
            CreateMap<UserEntity, GetAllUserModel>().ReverseMap();
            CreateMap<UserEntity, GetUserByIdModel>().ReverseMap();
            CreateMap<UserEntity, GetUserByUserNameAndPasswordModel>().ReverseMap();
            CreateMap<CustomerEntity, CreateCustomerModel>().ReverseMap();
            CreateMap<CustomerEntity, UpdateUserCommand>().ReverseMap();
            CreateMap<CustomerEntity, GetCustomersModel>().ReverseMap();
            CreateMap<CustomerEntity, GetCustomerByIdModel>().ReverseMap();
            CreateMap<CustomerEntity, GetCustomerByDocumentNumberModel>().ReverseMap();
            CreateMap<BookingEntity, CreateBookingModel>().ReverseMap();
        }
    }
}
