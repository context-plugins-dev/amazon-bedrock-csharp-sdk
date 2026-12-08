using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.LibraryIngestionJobs;

/// <summary>
/// The inputs of the InvokeDataAutomationLibraryIngestionJob operation.
/// </summary>
public sealed record InvokeDataAutomationLibraryIngestionJobRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }

    public DataAutomationLibrariesLibraryIngestionJobsRequest? Body { get; init; }
}
