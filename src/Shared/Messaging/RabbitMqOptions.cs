namespace Shared.Messaging;

public class RabbitMqOptions
{
    public const string SectionName = "RabbitMQ";
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "user";
    public string Password { get; set; } = "password";
    public string Exchange { get; set; } = "nymicro.events";
    public string Queue { get; set; } = "auth.blog.events";
}
