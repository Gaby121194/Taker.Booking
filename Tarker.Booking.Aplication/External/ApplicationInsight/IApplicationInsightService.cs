
using Tarker.Booking.Domain.Models.ApplicationInsight;

namespace Tarker.Booking.Aplication.External.ApplicationInsight
{
    public interface IApplicationInsightService
    {
        bool Execute(ApplicationInsightModel metric);
    }
}
