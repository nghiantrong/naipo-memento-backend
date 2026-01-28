using Services.Implement;
using Services.Interfaces;
using Services.Utils;

namespace NaiPoMemento_BE.ServiceExtension
{
    public static class ServiceExtension
    {
        public static IServiceCollection AddServiceExtensions(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IDiaryService, DiaryService>();
            services.AddScoped<IEventService, EventService>();

            services.AddScoped<TokenService>();
            services.AddScoped<ValidateUser>();

            return services;
        }
    }
}
