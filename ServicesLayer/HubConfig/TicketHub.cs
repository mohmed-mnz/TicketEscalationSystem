using Microsoft.AspNetCore.SignalR;

namespace ServicesLayer.HubConfig;

public class TicketHub : Hub
{
    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }
    public override Task OnDisconnectedAsync(Exception? exception)
    {
        return base.OnDisconnectedAsync(exception);
    }
    public async Task NotifyTicketEscalation(string message)
    {
        await Clients.All.SendAsync("TicketEscalated", message);
    }
    public async Task NotifyTicketUpdate(string message)
    {
        await Clients.All.SendAsync("TicketUpdated", message);
    }
    public async Task NotifyTicketCreation(string message)
    {
        await Clients.All.SendAsync("TicketAdded", message);
    }
}



