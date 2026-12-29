using Application.DTOs.Accounts;
using FluentAssertions;

namespace Presentation.Test;

public class UserAgeTests
{
    [Theory]
    [InlineData("1997-12-29", 29)] // the birthday itself
    [InlineData("1997-12-30", 28)] // one day before the birthday
    [InlineData("2000-02-29", 26)]
    [InlineData("2026-12-29", 0)]
    public void GetAge_ShouldCountFullYears(string birthDate, int expected)
    {
        UserDto.GetAge(DateOnly.Parse(birthDate), today: new DateOnly(2026, 12, 29)).Should().Be(expected);
    }

    [Fact]
    public void GetAge_WithoutABirthDate_ShouldBeNull()
    {
        UserDto.GetAge(null, new DateOnly(2026, 12, 29)).Should().BeNull();
    }
}
