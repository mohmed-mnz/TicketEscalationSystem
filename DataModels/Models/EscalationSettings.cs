namespace DataModels.Models;

public class EscalationSettings
{
    public int Id { get; set; }
    public int SupportToOperationsMinutes { get; set; } = 10;
    public int OperationsToAdminMinutes { get; set; } = 30;
    public int AdminCloseMinutes { get; set; } = 120;
}
