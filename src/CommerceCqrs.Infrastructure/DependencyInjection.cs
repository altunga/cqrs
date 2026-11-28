using CommerceCqrs.Application.Common.Caching;
using CommerceCqrs.Application.Common.Persistence;
using CommerceCqrs.Infrastructure.Caching;
using CommerceCqrs.Infrastructure.Persistence;
using CommerceCqrs.Infrastructure.Persistence.Interceptors;
using CommerceCqrs.Infrastructure.Persistence.Repositories;
using CommerceCqrs.Infrastructure.Persistence.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CommerceCqrs.Infrastructure;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddInfrastructure(IConfiguration configuration)
        {
            services.AddSingleton(TimeProvider.System);
            services.AddSingleton<AuditableEntityInterceptor>();

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=commerce_cqrs.db";

            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                options.UseSqlite(connectionString);
                options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
            });

            services.AddScoped<IReadDbContext>(sp => sp.GetRequiredService<AppDbContext>());
            services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

            services.AddScoped<ICategoryWriteRepository, CategoryWriteRepository>();
            services.AddScoped<IProductWriteRepository, ProductWriteRepository>();
            services.AddScoped<ICustomerWriteRepository, CustomerWriteRepository>();
            services.AddScoped<IOrderWriteRepository, OrderWriteRepository>();

            // Distributed memory cache + Singleton group-tracking cache service
            services.AddDistributedMemoryCache();
            services.AddSingleton<ICacheService, DistributedCacheService>();

            services.AddScoped<DatabaseSeeder>();

            return services;
        }
    }
}
