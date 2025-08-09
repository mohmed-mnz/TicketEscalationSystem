using DataModels.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer;

public class TicketsDBContext : DbContext
{
    public TicketsDBContext(DbContextOptions<TicketsDBContext> options) : base(options) { }
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<EscalationSettings> escalationSettings => Set<EscalationSettings>();
}
