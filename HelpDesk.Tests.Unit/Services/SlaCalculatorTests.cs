using Project.Enums;
using Project.Services;
using Xunit;

namespace HelpDesk.Tests.Unit.Services;

public sealed class SlaCalculatorTests
{
    [Theory]
    [InlineData(Priority.Critical, 4)]
    [InlineData(Priority.High, 8)]
    [InlineData(Priority.Normal, 24)]
    [InlineData(Priority.Low, 72)]
    public void CalculateSlaDeadline_KnownPriority_AddsExpectedHours(
        Priority priority,
        int expectedHours)
    {
        // Arrange
        var createdAt = new DateTimeOffset(
            2026, 10, 20, 10, 0, 0, TimeSpan.Zero);
        var sut = new SlaCalculator();

        // Act
        var deadline = sut.CalculateSlaDeadline(createdAt, priority);

        // Assert
        Assert.Equal(createdAt.AddHours(expectedHours), deadline);
    }

    [Fact]
    public void CalculateSlaDeadline_UnknownPriority_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var sut = new SlaCalculator();
        var createdAt = new DateTimeOffset(
            2026, 10, 20, 10, 0, 0, TimeSpan.Zero);

        // Act / Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => sut.CalculateSlaDeadline(createdAt, (Priority)999));
    }
}
