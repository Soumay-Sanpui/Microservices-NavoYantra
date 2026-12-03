namespace AuthService.Entities;

public class BlogActivity
{
    public Guid Id { get; set; }
    public string RoutingKey { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime ReceivedAt { get; set; }
}
