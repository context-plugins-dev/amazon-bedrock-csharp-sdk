using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeDataAutomation operation.
/// </summary>
public sealed record InvokeDataAutomationOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
