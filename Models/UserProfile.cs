using SQLite;

namespace HS.Models;

[Table("profiles")]
public class UserProfile
{
    [PrimaryKey]
    public string UserId { get; set; } = "";
    [MaxLength(64)]
    public string Nickname { get; set; } = "";
    public double? HeightCm { get; set; }
    public double? CurrentWeightKg { get; set; }
    public double? TargetWeightKg { get; set; }
    [MaxLength(16)]
    public string? TargetDateStr { get; set; }
    [MaxLength(32)]
    public string? ExerciseFrequency { get; set; }
    [MaxLength(16)]
    public string? BirthDateStr { get; set; }
    [MaxLength(16)]
    public string Gender { get; set; } = "";
    [MaxLength(32)]
    public string? GoalType { get; set; }
    [MaxLength(16)]
    public string? UnitsPreference { get; set; }
    public bool NotificationsEnabled { get; set; } = true;

    [Ignore]
    public DateOnly? TargetDate
    {
        get => string.IsNullOrEmpty(TargetDateStr) ? null : (DateOnly.TryParse(TargetDateStr, out var d) ? d : null);
        set => TargetDateStr = value?.ToString("yyyy-MM-dd");
    }

    [Ignore]
    public DateOnly? BirthDate
    {
        get => string.IsNullOrEmpty(BirthDateStr) ? null : (DateOnly.TryParse(BirthDateStr, out var d) ? d : null);
        set => BirthDateStr = value?.ToString("yyyy-MM-dd");
    }
}
