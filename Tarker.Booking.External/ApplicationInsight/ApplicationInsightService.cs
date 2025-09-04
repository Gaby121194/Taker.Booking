using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.Extensions.Configuration;
using Tarker.Booking.Aplication.External.ApplicationInsight;
using Tarker.Booking.Domain.Models.ApplicationInsight;

namespace Tarker.Booking.External.ApplicationInsight
{
    public class ApplicationInsightService : IApplicationInsightService
    {
        private readonly IConfiguration _configuration;

        public ApplicationInsightService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Execute(ApplicationInsightModel metric)
        {
            if (metric == null)
            {
                throw new ArgumentNullException(nameof(metric));
            }
            TelemetryConfiguration instrumentationKey = new TelemetryConfiguration();

            instrumentationKey.ConnectionString = _configuration["ApplicationInsightConnectionString"];
            var appInsights = new Microsoft.ApplicationInsights.TelemetryClient(instrumentationKey);
            var parameters = new Dictionary<string, string>
            {
                { "Detail", metric.Detail },
                { "Content", metric.Content },
                { "Id", metric.Id }
            };

            appInsights.TrackTrace(metric.Type, Microsoft.ApplicationInsights.DataContracts.SeverityLevel.Information, parameters);
            return true;
        }
    }
}
