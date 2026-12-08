using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationLibraries;

/// <summary>
/// The inputs of the CreateDataAutomationLibrary operation.
/// </summary>
public sealed record CreateDataAutomationLibraryRequest
{
    public DataAutomationLibrariesRequest? Body { get; init; }
}
