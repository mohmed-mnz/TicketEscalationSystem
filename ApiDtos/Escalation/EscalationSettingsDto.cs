namespace ApiDtos.Escalation;

public class EscalationSettingsDto
{
    public int SupportToOperationsMinutes { get; set; }
    public int OperationsToAdminMinutes { get; set; }
    public int AdminCloseMinutes { get; set; }
}
