using DataAcessLayer.Repositories;
using DataLayer.Interfaces;
using DataModels.Models;
using Microsoft.EntityFrameworkCore;

namespace DataLayer.Repositories;

public class SettingsRepository : Repository<EscalationSettings>,ISettingsRepository
{
    private readonly TicketsDBContext _context;
    public SettingsRepository(TicketsDBContext context):base(context)
    {
        _context = context;
    }
    public async Task<EscalationSettings> GetAsync()
    {
        return await _context.Set<EscalationSettings>().FirstOrDefaultAsync()?? throw new ApplicationException("there is no setteing here ");
    }
    public async Task UpdateAsync(EscalationSettings entity)
    {
        _context.Set<EscalationSettings>().Update(entity);
        await _context.SaveChangesAsync();
    }

}
