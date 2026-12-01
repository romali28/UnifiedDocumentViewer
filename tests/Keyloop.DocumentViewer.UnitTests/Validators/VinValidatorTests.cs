using Keyloop.DocumentViewer.Application.Validators;
using Xunit;

namespace Keyloop.DocumentViewer.UnitTests.Validators;

public class VinValidatorTests
{
    // Valid VIN formats.

    [Theory]
    [InlineData("1HGCM82633A004352")]
    [InlineData("1hgcm82633a004352")]
    [InlineData("1HgCm82633a004352")]
    [InlineData("  1HGCM82633A004352  ")]
    [InlineData("12345678901234567")]
    [InlineData("ABCDEFGHJKLMNPRST")]
    [InlineData("\t1HGCM82633A004352\n")]
    public void IsValid_WhenVinFormatIsValid_ReturnsTrue(
        string vin)
    {
        // Act
        bool result = VinValidator.IsValid(vin);

        // Assert
        Assert.True(result);
    }

    // Invalid VIN lengths.

    [Theory]
    [InlineData("ABC123")]
    [InlineData("1HGCM82633A00435")]
    [InlineData("1HGCM82633A0043521")]
    [InlineData("A")]
    public void IsValid_WhenVinLengthIsInvalid_ReturnsFalse(
        string vin)
    {
        bool result = VinValidator.IsValid(vin);

        Assert.False(result);
    }

    // Prohibited characters: I, O and Q.

    [Theory]
    [InlineData("1HGCM82633I004352")]
    [InlineData("1HGCM82633O004352")]
    [InlineData("1HGCM82633Q004352")]
    [InlineData("1HGCM82633i004352")]
    [InlineData("1HGCM82633o004352")]
    [InlineData("1HGCM82633q004352")]
    public void IsValid_WhenVinContainsProhibitedCharacters_ReturnsFalse(
        string vin)
    {
        bool result = VinValidator.IsValid(vin);

        Assert.False(result);
    }

    // Invalid characters.

    [Theory]
    [InlineData("1HGCM82633@004352")]
    [InlineData("1HGCM82633-004352")]
    [InlineData("1HGCM82633_004352")]
    [InlineData("1HGCM82633 004352")]
    [InlineData("1HGCM82633/004352")]
    [InlineData("1HGCM82633.004352")]
    [InlineData("1HGCM82633\t004352")]
    [InlineData("1HGCM82633\n004352")]
    [InlineData("1HGCM82633É004352")]
    [InlineData("1HGCM82633１004352")]
    public void IsValid_WhenVinContainsInvalidCharacters_ReturnsFalse(
        string vin)
    {
        bool result = VinValidator.IsValid(vin);

        Assert.False(result);
    }

    // Null, empty and whitespace values.

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("     ")]
    [InlineData("\t")]
    [InlineData("\n")]
    public void IsValid_WhenVinIsNullOrWhitespace_ReturnsFalse(
        string? vin)
    {
        bool result = VinValidator.IsValid(vin);

        Assert.False(result);
    }

    // VIN normalization.

    [Theory]
    [InlineData(
        "1hgcm82633a004352",
        "1HGCM82633A004352")]
    [InlineData(
        "  1HGCM82633A004352  ",
        "1HGCM82633A004352")]
    [InlineData(
        "  1hgcm82633a004352  ",
        "1HGCM82633A004352")]
    [InlineData(
        "1HGCM82633A004352",
        "1HGCM82633A004352")]
    [InlineData(
        "\t1hgcm82633a004352\n",
        "1HGCM82633A004352")]
    public void Normalize_WhenVinIsProvided_ReturnsNormalizedVin(
        string vin,
        string expected)
    {
        string result = VinValidator.Normalize(vin);

        Assert.Equal(expected, result);
    }

    // Normalization of empty input.

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Normalize_WhenVinIsNullOrWhitespace_ReturnsEmptyString(
        string? vin)
    {
        string result = VinValidator.Normalize(vin);

        Assert.Equal(string.Empty, result);
    }

    // Malformed VIN values must not be silently repaired.

    [Fact]
    public void Normalize_WhenVinContainsInternalSpace_PreservesInternalSpace()
    {
        // Arrange
        string vin = "1hgcm82633 004352";

        // Act
        string result = VinValidator.Normalize(vin);

        // Assert
        Assert.Equal("1HGCM82633 004352", result);
        Assert.False(VinValidator.IsValid(result));
    }
}
