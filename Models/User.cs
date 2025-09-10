namespace UserSessionApp.Api.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime LastAccess { get; set; } = DateTime.UtcNow;
}
