using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeDataAutomationAsync operation.
/// </summary>
public sealed record InvokeDataAutomationAsyncOperationRequest
{
    public required XAmzTargetInvokeDataAutomationAsync XAmzTarget { get; init; }
}
