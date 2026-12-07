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
    public void Calculate_CombinedScenarios_ReturnsExpectedHours(
        WorkCategories category, int prodYear, int severity, int activeWorks, int currentYear, double expected)
    {
        var result = WorkHourCalculator.Calculate(category, prodYear, severity, activeWorks, currentYear);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(2021, 3, 2, 3.2)]   // kor=5 (1.0), súly=3 (0.4), terhelés=2 (1.0)
    [InlineData(2016, 7, 5, 5.76)]  // kor=10 (1.0), súly=7 (0.6), terhelés=5 (1.2)
    [InlineData(2006, 9, 7, 17.92)] // kor=20 (2.0), súly=9 (0.8), terhelés=7 (1.4)
    public void Calculate_BoundaryValues_AppliesCorrectWeights(
        int prodYear, int severity, int activeWorks, double expected)
    {
        var result = WorkHourCalculator.Calculate(WorkCategories.Motor, prodYear, severity, activeWorks, 2026);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void Calculate_FutureProductionYear_TreatedAsZeroAge()
    {
        var result = WorkHourCalculator.Calculate(WorkCategories.Motor, 2028, 10, 0, 2026);
        Assert.Equal(4.0, result); // 8 * 0.5 * 1.0 * 1.0
    }
}