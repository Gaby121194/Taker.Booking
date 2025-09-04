using Microsoft.Extensions.DependencyInjection;

namespace Tarker.Booking.Coommon
{
    public static class DependencyInjectionService
    {
        public static IServiceCollection AddCommon(this IServiceCollection services)
        {
            // Add your service registrations here
            // services.AddTransient<IMyService, MyService>();
            return services;
        }
    }   
}
