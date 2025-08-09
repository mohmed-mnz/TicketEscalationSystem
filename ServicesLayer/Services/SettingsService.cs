using ApiDtos.Escalation;
using DataLayer.Interfaces;
using DataModels.Models;
using ServicesLayer.Interfaces;

namespace ServicesLayer.Services;

public class SettingsService : ISettingsService
{
    private readonly ISettingsRepository _repo;

    public SettingsService(ISettingsRepository repo)
    {
        _repo = repo;
    }

    public async Task<EscalationSettingsDto> GetSettingsAsync()
    {
        var entity = await _repo.GetAsync();

        if (entity == null)
        {
            entity = new EscalationSettings
            {
                SupportToOperationsMinutes = 10,
                OperationsToAdminMinutes = 30,
                AdminCloseMinutes = 120
            };

            await _repo.InsertAsync(entity);
            await _repo.Commit();
        }

        return new EscalationSettingsDto
        {
            SupportToOperationsMinutes = entity.SupportToOperationsMinutes,
            OperationsToAdminMinutes = entity.OperationsToAdminMinutes,
            AdminCloseMinutes = entity.AdminCloseMinutes
        };
    }


    public async Task UpdateSettingsAsync(EscalationSettingsDto settings)
    {
        var entity = await _repo.GetAsync();
        entity.SupportToOperationsMinutes = settings.SupportToOperationsMinutes;
        entity.OperationsToAdminMinutes = settings.OperationsToAdminMinutes;
        entity.AdminCloseMinutes = settings.AdminCloseMinutes;

        await _repo.UpdateAsync(entity);
    }
}
