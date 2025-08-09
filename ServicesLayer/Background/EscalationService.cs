using DataModels.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ServicesLayer.Interfaces;

namespace ServicesLayer.Background;

public class EscalationService(IServiceScopeFactory _scopeFactory, ILogger<EscalationService> _logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope();
            var ticketService = scope.ServiceProvider.GetRequiredService<ITicketService>();

            try
            {
                await ticketService.HandleAutoEscalationAsync(); 
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during ticket escalation");
            }

            await Task.Delay(TimeSpan.FromMinutes(2), stoppingToken); 
        }
    }
   



}
