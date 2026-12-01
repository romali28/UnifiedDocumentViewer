using System.Diagnostics.Metrics;
using Keyloop.DocumentViewer.Domain.Enums;

namespace Keyloop.DocumentViewer.Application.Observability;

public static class DocumentViewerMetrics
{
    public const string MeterName =
        "Keyloop.DocumentViewer";

    private static readonly Meter Meter =
        new(MeterName, "1.0.0");

    private static readonly Counter<long> SearchRequests =
        Meter.CreateCounter<long>(
            "documentviewer.search.requests",
            description: "Number of valid searches initiated.");

    private static readonly Counter<long> SearchResults =
        Meter.CreateCounter<long>(
            "documentviewer.search.results",
            description: "Number of completed search outcomes.");

    private static readonly Counter<long> DocumentsRetrieved =
        Meter.CreateCounter<long>(
            "documentviewer.documents.retrieved");

    private static readonly Counter<long> ExternalFailures =
        Meter.CreateCounter<long>(
            "documentviewer.external.failures");

    private static readonly Counter<long> PersistenceFailures =
        Meter.CreateCounter<long>(
            "documentviewer.persistence.failures");

    private static readonly Histogram<double> SearchDuration =
        Meter.CreateHistogram<double>(
            "documentviewer.search.duration",
            unit: "ms");

    private static readonly Histogram<double> ExternalDuration =
        Meter.CreateHistogram<double>(
            "documentviewer.external.duration",
            unit: "ms");

    public static void RecordSearchStarted()
    {
        SearchRequests.Add(1);
    }

    public static void RecordSearchCompleted(
        SearchStatus status,
        int documentCount,
        double durationMs)
    {
        var statusTag = new KeyValuePair<string, object?>(
            "status", status.ToString());

        SearchResults.Add(1, statusTag);

        DocumentsRetrieved.Add(documentCount, statusTag);

        SearchDuration.Record(durationMs, statusTag);
    }

    public static void RecordExternalOperation(
        DocumentSource source,
        double durationMs)
    {
        ExternalDuration.Record(
            durationMs,
            new KeyValuePair<string, object?>(
                "source", source.ToString()));
    }

    public static void RecordExternalFailure(
        DocumentSource source)
    {
        ExternalFailures.Add(
            1,
            new KeyValuePair<string, object?>(
                "source", source.ToString()));
    }

    public static void RecordPersistenceFailure()
    {
        PersistenceFailures.Add(1);
    }
}