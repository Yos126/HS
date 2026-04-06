using SQLite;

namespace HS.Models;

[Table("users")]
public class AppUser
{
    [PrimaryKey]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(256)]
    public string Email { get; set; } = "";
    [MaxLength(256)]
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}
