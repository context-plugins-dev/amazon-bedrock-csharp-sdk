namespace AmazonBedrock.Requests.LibraryIngestionJobs;

/// <summary>
/// The inputs of the GetDataAutomationLibraryIngestionJob operation.
/// </summary>
public sealed record GetDataAutomationLibraryIngestionJobRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }

    /// <summary>
    /// ARN of the DataAutomationLibraryIngestionJob
    /// </summary>
    public required string JobArn { get; init; }
}
