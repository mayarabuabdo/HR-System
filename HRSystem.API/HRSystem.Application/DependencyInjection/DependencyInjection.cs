using HRSystem.Application.Common.Mapping;
using HRSystem.Application.Interfaces.IServices;
using HRSystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HRSystem.Application.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IDepartmentServices,DepartmentServices>();
            return services;


        }
    }
}
