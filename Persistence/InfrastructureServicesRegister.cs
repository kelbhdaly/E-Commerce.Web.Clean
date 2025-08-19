using DomainLayer.Model.IdentityModule;
using Microsoft.AspNetCore.Identity;
using Persistence.Identity;
using StackExchange.Redis;

namespace Persistence
{
    public static class InfrastructureServicesRegister
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<StoreDbContext>(options =>
                  options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IDataSeeding, DataSeeding>();
            services.AddScoped<IUnitOFWork, UnitOFWork>();
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<ICacheRepository, CacheRepository>();
            services.AddSingleton<IConnectionMultiplexer>((_) =>
            {
              return  ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection"));
            });
            services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();

            services.AddDbContext<StoreIdentityDbContext>(options =>
                  options.UseSqlServer(configuration.GetConnectionString("IdentityConnection")));
            return services;
        }
    }
}
