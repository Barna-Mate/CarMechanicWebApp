using Mechanic.Shared.Enums;

namespace MechanicAPI.Services;

public static class WorkHourCalculator
{
    public static double Calculate(
        WorkCategories category,
        int productionDate,
        int severity,
        int activeWorkCount,
        int? currentYear = null)
    {
        int year = currentYear ?? DateTime.Now.Year;
        int age = Math.Max(0, year - productionDate);

        double categoryHours = (int)category;

        double ageFactor = age switch
        {
            < 5 => 0.5,
            <= 10 => 1.0,
            < 20 => 1.5,
            _ => 2.0
        };

        double severityFactor = severity switch
        {
            <= 2 => 0.2,
            <= 4 => 0.4,
            <= 7 => 0.6,
            <= 9 => 0.8,
            _ => 1.0
        };

        double workloadFactor = activeWorkCount switch
        {
            <= 2 => 1.0,
            <= 5 => 1.2,
            <= 7 => 1.4,
            _ => 2.0
        };

        return Math.Round(categoryHours * ageFactor * severityFactor * workloadFactor, 2);
    }
}