using Domain.Security;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure
{
    public static class DatabaseExtensions
    {
        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            using IServiceScope scope = app.Services.CreateScope();
            var dbContext = scope
                .ServiceProvider
                .GetRequiredService<ApplicationDbContext>();

            var manager = scope.ServiceProvider.GetRequiredService<UserManager<CustomIdentityUser>>();

            dbContext.Database.MigrateAsync().GetAwaiter().GetResult();

            await SeedData(dbContext, manager);

           // return app; // если метод должен возвращать WebApplication, либо измените сигнатуру на Task
        }

        private static async Task SeedData(ApplicationDbContext dbContext, UserManager<CustomIdentityUser> manager)
        {
            await SeedTopicsAsync(dbContext);


            if (!manager.Users.Any())
            {

                foreach (var user in InitialData.Users)
                {
                    await manager.CreateAsync(user, "111");
                }
            }
        }

        private static async Task SeedTopicsAsync(ApplicationDbContext dbContext)
        {
            if (!await dbContext.Topics.AnyAsync()) 
            {
                await dbContext.Topics.AddRangeAsync(InitialData.Topics);
                await dbContext.SaveChangesAsync();
            }

           
        }
    }
}
