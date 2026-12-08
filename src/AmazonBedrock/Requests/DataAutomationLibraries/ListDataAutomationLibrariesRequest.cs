using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationLibraries;

/// <summary>
/// The inputs of the ListDataAutomationLibraries operation.
/// </summary>
public sealed record ListDataAutomationLibrariesRequest
{
    public DataAutomationLibrariesRequestListDataAutomationLibraries? Body { get; init; }
}
