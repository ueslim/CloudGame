using CloudGames.BFF.Orders.Settings;

namespace CloudGames.BFF.Orders.Configurations
{
    public static class ApiConfig
    {
        public static void AddApiConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllers();

            services.AddEndpointsApiExplorer();

            services.Configure<AppServicesSettings>(configuration);

            var allowedOrigin = "http://localhost:4200";

            services.AddCors(options =>
            {
                options.AddPolicy("SpaCorsPolicy", policy =>
                {
                    policy
                        .WithOrigins(allowedOrigin)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
                });
            });
        }
    }
}