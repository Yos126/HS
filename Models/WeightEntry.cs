using SQLite;

namespace HS.Models;

[Table("weight_entries")]
public class WeightEntry
{
    [PrimaryKey]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    [MaxLength(64)]
    public string UserId { get; set; } = "";
    public double WeightKg { get; set; }
    public DateTime RecordedAt { get; set; }
    [MaxLength(256)]
    public string? Note { get; set; }
}
