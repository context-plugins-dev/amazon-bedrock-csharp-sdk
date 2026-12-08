namespace AmazonBedrock.Requests.DataAutomationLibraries;

/// <summary>
/// The inputs of the GetDataAutomationLibrary operation.
/// </summary>
public sealed record GetDataAutomationLibraryRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }
}
