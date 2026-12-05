using Mechanic.Shared.Enums;
using MechanicAPI.Services;
using Xunit;

namespace API.tests;

public class WorkHourCalculatorTests
{
    [Theory]
    [InlineData(WorkCategories.Karosszeria, 2024, 1, 0, 2026, 0.3)]     // 3 * 0.5 * 0.2 * 1.0
    [InlineData(WorkCategories.Motor, 2018, 5, 3, 2026, 5.76)]          // 8 * 1.0 * 0.6 * 1.2
    [InlineData(WorkCategories.Futomu, 2010, 8, 6, 2026, 10.08)]        // 6 * 1.5 * 0.8 * 1.4
    [InlineData(WorkCategories.Fekberendezes, 2000, 10, 8, 2026, 16.0)] // 4 * 2.0 * 1.0 * 2.0
    public void Calculate_ReturnsExpectedHours(
        WorkCategories category, int prodYear, int severity, int activeWorks, int currentYear, double expected)
    {
        var result = WorkHourCalculator.Calculate(category, prodYear, severity, activeWorks, currentYear);
        Assert.Equal(expected, result);
    }
}