using DataModels.Models;

namespace DataLayer.Interfaces;

public interface ISettingsRepository : IRepository<EscalationSettings>
{
    Task<EscalationSettings> GetAsync();
    Task UpdateAsync(EscalationSettings entity);
}
