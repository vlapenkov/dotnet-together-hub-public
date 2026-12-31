using Application;
using Application.Security.Services;
using Infrastructure.Security.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
                IConfiguration configuration
            )
        {
            services.AddDbContext<ApplicationDbContext>(opt => opt.UseSqlite(configuration.GetConnectionString("SqlLiteConnection")));

            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

            services.AddScoped<IUserAccessor, UserAccessor>();

            services.AddHttpContextAccessor();

            return services;
        }
    }
}
