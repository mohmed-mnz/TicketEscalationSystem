using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiDtos.Ticket;

public class TicketAddDto
{
    [Required(ErrorMessage = "Title is required")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}
