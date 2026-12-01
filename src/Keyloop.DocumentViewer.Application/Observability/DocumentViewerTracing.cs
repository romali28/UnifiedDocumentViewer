using System.Diagnostics;

namespace Keyloop.DocumentViewer.Application.Observability;

public static class DocumentViewerTracing
{
    public const string SourceName =
        "Keyloop.DocumentViewer";

    public static readonly ActivitySource ActivitySource =
        new(SourceName, "1.0.0");
}