using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetDataAutomationStatus operation.
/// </summary>
public sealed record GetDataAutomationStatusOperationRequest
{
    public required XAmzTargetGetDataAutomationStatus XAmzTarget { get; init; }
}
