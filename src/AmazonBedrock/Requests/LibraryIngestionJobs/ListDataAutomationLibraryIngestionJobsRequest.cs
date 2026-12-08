using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.LibraryIngestionJobs;

/// <summary>
/// The inputs of the ListDataAutomationLibraryIngestionJobs operation.
/// </summary>
public sealed record ListDataAutomationLibraryIngestionJobsRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }

    public DataAutomationLibrariesLibraryIngestionJobsRequestListDataAutomationLibraryIngestionJobs? Body { get; init; }
}
