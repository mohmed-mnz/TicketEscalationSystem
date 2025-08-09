using ApiDtos.Escalation;

namespace ServicesLayer.Interfaces;

public interface ISettingsService
{
    Task<EscalationSettingsDto> GetSettingsAsync();
    Task UpdateSettingsAsync(EscalationSettingsDto settings);
}
