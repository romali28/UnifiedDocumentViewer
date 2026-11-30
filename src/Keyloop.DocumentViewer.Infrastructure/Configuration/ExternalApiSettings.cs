namespace Keyloop.DocumentViewer.Infrastructure.Configuration;

public class ExternalApiSettings
{
    public const string SectionName = "ExternalApis";

    public ExternalApiOptions Sales { get; set; } = new();

    public ExternalApiOptions Service { get; set; } = new();
}

public class ExternalApiOptions
{
    public string BaseUrl { get; set; } = string.Empty;

    public int TimeoutSeconds { get; set; } = 3;

    public string Mode { get; set; } = "success";
}