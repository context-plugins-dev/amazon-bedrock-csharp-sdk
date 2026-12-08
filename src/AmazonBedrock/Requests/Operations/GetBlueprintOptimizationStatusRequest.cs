namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetBlueprintOptimizationStatus operation.
/// </summary>
public sealed record GetBlueprintOptimizationStatusRequest
{
    /// <summary>
    /// Invocation arn.
    /// </summary>
    public required string InvocationArn { get; init; }
}
