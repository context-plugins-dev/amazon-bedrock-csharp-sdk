using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the InvokeBlueprintOptimizationAsync operation.
/// </summary>
public sealed record InvokeBlueprintOptimizationAsyncOperationRequest
{
    public InvokeBlueprintOptimizationAsyncRequest? Body { get; init; }
}
