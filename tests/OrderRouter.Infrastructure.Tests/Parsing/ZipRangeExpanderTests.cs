using OrderRouter.Domain.Entities;
using OrderRouter.Infrastructure.Parsing;
using Xunit;

namespace OrderRouter.Infrastructure.Tests.Parsing;

public class ZipRangeExpanderTests
{
    private readonly ZipRangeExpander _expander = new();

    [Fact]
    public void Parse_SingleZip_ReturnsExactZip()
    {
        // Arrange
        var input = "10001";

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Equal(["10001"], result.ExactZips);
        Assert.Empty(result.Ranges);
    }

    [Fact]
    public void Parse_SmallRange_ExpandsToExactZips()
    {
        // Arrange
        var input = "10001-10005";

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Equal(["10001", "10002", "10003", "10004", "10005"], result.ExactZips);
        Assert.Empty(result.Ranges);
    }

    [Fact]
    public void Parse_LargeRange_StoresAsRange()
    {
        // Arrange
        var input = "20000-21000"; // Range size = 1001 > 500

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Empty(result.ExactZips);
        Assert.Single(result.Ranges);
        Assert.Equal(20000, result.Ranges[0].Start);
        Assert.Equal(21000, result.Ranges[0].End);
    }

    [Fact]
    public void Parse_NationalRange_NeverExpands()
    {
        // Arrange
        var input = "00100-99999";

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Empty(result.ExactZips);
        Assert.Single(result.Ranges);
        Assert.Equal(100, result.Ranges[0].Start);
        Assert.Equal(99999, result.Ranges[0].End);
    }

    [Fact]
    public void Parse_MixedInput_HandlesAllTypes()
    {
        // Arrange
        var input = "10001, 10005-10007, 20000-21000, 30001";

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Equal(["10001", "10005", "10006", "10007", "30001"], result.ExactZips);
        Assert.Single(result.Ranges); // Only the large range 20000-21000

        // Large range stays as range
        var largeRange = result.Ranges[0];
        Assert.Equal(20000, largeRange.Start);
        Assert.Equal(21000, largeRange.End);
    }

    [Fact]
    public void Parse_EmptyString_ReturnsEmpty()
    {
        // Arrange
        var input = "";

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Empty(result.ExactZips);
        Assert.Empty(result.Ranges);
    }

    [Fact]
    public void Parse_WhitespaceOnly_ReturnsEmpty()
    {
        // Arrange
        var input = "   ";

        // Act
        var result = _expander.Parse(input);

        // Assert
        Assert.Empty(result.ExactZips);
        Assert.Empty(result.Ranges);
    }

    [Fact]
    public void ZipRange_Contains_InRange_ReturnsTrue()
    {
        // Arrange
        var range = new ZipRange(10000, 20000);

        // Act & Assert
        Assert.True(range.Contains("15000"));
        Assert.True(range.Contains("10000"));
        Assert.True(range.Contains("20000"));
    }

    [Fact]
    public void ZipRange_Contains_OutOfRange_ReturnsFalse()
    {
        // Arrange
        var range = new ZipRange(10000, 20000);

        // Act & Assert
        Assert.False(range.Contains("05000"));
        Assert.False(range.Contains("25000"));
    }

    [Fact]
    public void ZipRange_Contains_InvalidZip_ReturnsFalse()
    {
        // Arrange
        var range = new ZipRange(10000, 20000);

        // Act & Assert
        Assert.False(range.Contains("invalid"));
        Assert.False(range.Contains(""));
    }
}