namespace api.Models;

public class Contact
{
    public string Role { get; set; } = string.Empty;
    public required string Name { get; set; }
    public required string Phone { get; set; }
}
