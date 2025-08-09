using DataModels.Enums;

namespace DataModels.Models;

public partial class Ticket
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedTime { get; set; } = DateTime.Now;
    public DepartmentLevel AssignedDepartment { get; set; } = DepartmentLevel.Support;
    public TicketStatus Status { get; set; } = TicketStatus.Pending;
    public DateTime LastUpdatedTime { get; set; } = DateTime.Now;
    public string? ResponseNotes { get; set; }
    public bool IsResponded { get; set; } = false;
}
