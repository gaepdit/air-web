using System.ComponentModel;

namespace AirWeb.Domain.Core.Entities;

public record UserPreferences
{
    public ThemePreference Theme { get; set; } = ThemePreference.Auto;
    public bool? EnableSnowFall { get; set; } = true;

    // Limit snowfall to first two weeks and last two weeks of the year
    public static bool IsSnowFallDate() => DateTime.Today.DayOfYear % 351 < 15;
}

public enum ThemePreference
{
    [Description("auto")] Auto,
    [Description("light")] Light,
    [Description("dark")] Dark,
}
