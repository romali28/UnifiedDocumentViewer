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

    public int TotalTimeoutSeconds { get; set; } = 8;

    public int MaxRetryAttempts { get; set; } = 1;

    public int RetryDelayMilliseconds { get; set; } = 200;

    public string Mode { get; set; } = "success";
}