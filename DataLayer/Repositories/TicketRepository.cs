using DataAcessLayer.Repositories;
using DataLayer.Interfaces;
using DataModels.Enums;
using DataModels.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;

public class TicketRepository : Repository<Ticket>, ITicketRepository
{
    private readonly TicketsDBContext _context;
    public TicketRepository(TicketsDBContext context) : base(context)
    {
        _context = context;
    }
    public async Task<List<Ticket>> GetAllTickets() => await _context.Tickets.ToListAsync();
    public async Task<List<Ticket>> GetAllTicketsPending() => await _context.Tickets.Where(x=>x.Status== TicketStatus.Pending).ToListAsync();
    
    public async Task<Ticket?> GetTicketById(int id) => await _context.Tickets.FindAsync(id);

    public async Task<Ticket> AddTicket(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
        await _context.SaveChangesAsync();
        return ticket;
    }
    public async Task<List<Ticket>> GetAllByIdsAsync(List<int> ids) => await _context.Tickets.Where(t => ids.Contains(t.Id)).ToListAsync();

    public async Task<List<Ticket>> GetAllTicketsBasedOnFilter(string? department, string? status)
    {
        var query = _context.Tickets.AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<TicketStatus>(status, out var parsedStatus))
        {
            query = query.Where(x => x.Status == parsedStatus);
        }

        if (!string.IsNullOrEmpty(department) && Enum.TryParse<DepartmentLevel>(department, out var parsedDepartment))
        {
            query = query.Where(x => x.AssignedDepartment == parsedDepartment);
        }

        return await query.ToListAsync();
    }

}
