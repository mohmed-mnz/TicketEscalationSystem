using DataModels.Models;

namespace DataLayer.Interfaces;

public interface ITicketRepository : IRepository<Ticket>
{
    Task<List<Ticket>> GetAllTickets();
    Task<Ticket?> GetTicketById(int id);
    Task<Ticket> AddTicket(Ticket ticket);
    Task<List<Ticket>> GetAllTicketsPending();
    Task<List<Ticket>> GetAllTicketsBasedOnFilter(string Department , string status);
    Task<List<Ticket>> GetAllByIdsAsync(List<int> ids);
}
