using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Domain.Models;

namespace Tarker.Booking.Aplication.Features
{
    public static class ResponseApiService
    {
        static public BaseResponseModel Response(int statusCode, object data = null, string message = null)
        {
            var success = statusCode >= 200 && statusCode < 300;

            return new BaseResponseModel
            {
                StatusCode = statusCode,
                Message = message,
                Data = data,
                Success = success
            };
        }
    }
}
