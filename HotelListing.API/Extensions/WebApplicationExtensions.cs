using Microsoft.AspNetCore.Builder;

namespace HotelListing.API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static WebApplication ConfigureApiPipeline(this WebApplication app)
        {
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // Authentication should be applied here when added: app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            return app;
        }
    }
}
