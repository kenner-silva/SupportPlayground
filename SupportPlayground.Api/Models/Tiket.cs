namespace SupportPlayground.Api.Models;

public class Ticket
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string Severity { get; set; } = "Low";
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
