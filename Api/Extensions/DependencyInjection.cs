using Api.Handlers;

namespace Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiServices(
            this IServiceCollection services,
                IConfiguration configuration
            )
        {

            services.AddExceptionHandler<CustomExceptionHandler>();
            services.AddProblemDetails();
            services.AddControllers();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddIdentityServices(configuration);

            return services;
        }
    }
}
