using HotelListing.API.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace HotelListing.API.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            // Controllers and API behaviors
            services.AddControllers();

            // OpenAPI / Swagger registration (kept here for grouping)
            services.AddOpenApi();

            // Application repositories / services
            services.AddSingleton<ICountryRepository, CountryRepository>();

            return services;
        }
    }
}
