using DataAcessLayer.Repositories;
using DataLayer.Interfaces;
using DataLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DataLayer;

public static class DataAccessLayerDi
{
    public static void RegisterDataAccessLayerDi(this IServiceCollection services)
    {
            services.AddDbContext<TicketsDBContext>(options =>
            options.UseInMemoryDatabase("TicketDb"),
            ServiceLifetime.Singleton);

        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

    }

}
