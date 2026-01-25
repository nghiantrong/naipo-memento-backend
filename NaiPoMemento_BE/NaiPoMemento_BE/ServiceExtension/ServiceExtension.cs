using Services.Implement;
using Services.Interfaces;

namespace NaiPoMemento_BE.ServiceExtension
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddServiceExtensions(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();

            
            return services;
        }
    }
}
