using HRSystem.Application.Common.Mapping;
using Microsoft.Extensions.DependencyInjection;

namespace HRSystem.Application.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(MappingProfile));

            return services;


        }
    }
}
