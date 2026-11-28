using CommerceCqrs.Application.Common.Mapping;
using CommerceCqrs.Application.Common.Options;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CommerceCqrs.Application;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication(IConfiguration configuration)
        {
            services.Configure<CacheOptions>(configuration.GetSection(CacheOptions.SectionName));

            services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

            services.AddSingleton<ICategoryMapper, CategoryMapper>();
            services.AddSingleton<IProductMapper, ProductMapper>();
            services.AddSingleton<ICustomerMapper, CustomerMapper>();
            services.AddSingleton<IOrderMapper, OrderMapper>();

            return services;
        }
    }
}
