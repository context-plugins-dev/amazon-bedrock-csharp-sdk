namespace AmazonBedrock.Requests.DataAutomationLibraries;

/// <summary>
/// The inputs of the DeleteDataAutomationLibrary operation.
/// </summary>
public sealed record DeleteDataAutomationLibraryRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }
}
