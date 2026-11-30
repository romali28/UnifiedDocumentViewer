using System.Text.RegularExpressions;

namespace Keyloop.DocumentViewer.Application.Validators;

public static class VinValidator
{
    private static readonly Regex VinPattern = new(
        @"\A[A-HJ-NPR-Z0-9]{17}\z",
        RegexOptions.Compiled |
        RegexOptions.CultureInvariant);

    public static string Normalize(string? vin)
    {
        return vin?.Trim().ToUpperInvariant()
            ?? string.Empty;
    }

    public static bool IsValid(string? vin)
    {
        if (string.IsNullOrWhiteSpace(vin))
        {
            return false;
        }

        string normalizedVin = Normalize(vin);

        return VinPattern.IsMatch(normalizedVin);
    }
}