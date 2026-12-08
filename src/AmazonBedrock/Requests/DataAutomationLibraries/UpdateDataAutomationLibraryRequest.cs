using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationLibraries;

/// <summary>
/// The inputs of the UpdateDataAutomationLibrary operation.
/// </summary>
public sealed record UpdateDataAutomationLibraryRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }

    public DataAutomationLibrariesRequestUpdateDataAutomationLibrary? Body { get; init; }
}
