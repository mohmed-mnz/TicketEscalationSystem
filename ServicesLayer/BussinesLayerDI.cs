using DataLayer.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using ServicesLayer.Interfaces;
using ServicesLayer.Profiler;
using ServicesLayer.Services;

namespace ServicesLayer;

public static class BussinesLayerDI
{
    public static void RegisterBussinesLayerDi(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(TicketProfile).Assembly);
        services.AddScoped<ITicketService,TicketService>();
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISettingsService, SettingsService>();

    }
}
