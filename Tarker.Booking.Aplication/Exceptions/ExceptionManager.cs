using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tarker.Booking.Aplication.External.ApplicationInsight;
using Tarker.Booking.Aplication.Features;
using Tarker.Booking.Common.Constants;
using Tarker.Booking.Domain.Models.ApplicationInsight;

namespace Tarker.Booking.Aplication.Exceptions
{
    public class ExceptionManager : IExceptionFilter
    {
        private readonly IApplicationInsightService _applicationInsightService;
        public ExceptionManager(IApplicationInsightService applicationInsightService)
        {
            _applicationInsightService = applicationInsightService;
        }

        public void OnException(ExceptionContext context)
        {
            var metric = new ApplicationInsightModel(ApplicationInsightConstants.METRIC_TYPE_ERROR, context.Exception.ToString(), context.Exception.Message);

            _applicationInsightService.Execute(metric);

            context.Result = new ObjectResult(ResponseApiService.Response(
                StatusCodes.Status500InternalServerError, null, context.Exception.Message));

            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        } 
    }
}
