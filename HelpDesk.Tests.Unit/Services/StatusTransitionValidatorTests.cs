using Project.Enums;
using Project.Services;
using Xunit;

namespace HelpDesk.Tests.Unit.Services;

public sealed class StatusTransitionValidatorTests
{
    public static IEnumerable<object[]> AllowedTransitions =>
    [
        [Status.New, Status.InProgress],
        [Status.New, Status.Cancelled],
        [Status.InProgress, Status.Resolved],
        [Status.InProgress, Status.Cancelled],
        [Status.Resolved, Status.Closed]
    ];

    public static IEnumerable<object[]> InvalidTransitions
    {
        get
        {
            var allowed = new HashSet<(Status From, Status To)>
            {
                (Status.New, Status.InProgress),
                (Status.New, Status.Cancelled),
                (Status.InProgress, Status.Resolved),
                (Status.InProgress, Status.Cancelled),
                (Status.Resolved, Status.Closed)
            };

            foreach (var from in Enum.GetValues<Status>())
            {
                foreach (var to in Enum.GetValues<Status>())
                {
                    if (!allowed.Contains((from, to)))
                    {
                        yield return [from, to];
                    }
                }
            }
        }
    }

    [Theory]
    [MemberData(nameof(AllowedTransitions))]
    public void IsTransitionAllowed_AllowedPair_ReturnsTrue(
        Status from,
        Status to)
    {
        // Arrange
        var sut = new StatusTransitionValidator();

        // Act
        var result = sut.IsTransitionAllowed(from, to);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [MemberData(nameof(InvalidTransitions))]
    public void IsTransitionAllowed_DisallowedPair_ReturnsFalse(
        Status from,
        Status to)
    {
        // Arrange
        var sut = new StatusTransitionValidator();

        // Act
        var result = sut.IsTransitionAllowed(from, to);

        // Assert
        Assert.False(result);
    }
}
