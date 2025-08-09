using ApiDtos.Escalation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServicesLayer.Interfaces;

namespace TicketEscalationSystem.Controllers;

[ApiController]
public class EscalationSettingsController : ControllerBase
{
    private readonly ISettingsService _settingsService;

    public EscalationSettingsController(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    [HttpGet("api/admin/escalation-settings")]
    public async Task<IActionResult> GetSettings()
    {
        var settings = await _settingsService.GetSettingsAsync();
        return Ok(settings);
    }

    [HttpPut("api/admin/escalation-settings")]
    public async Task<IActionResult> UpdateSettings(EscalationSettingsDto dto)
    {
        await _settingsService.UpdateSettingsAsync(dto);
        return Ok();
    }
}
