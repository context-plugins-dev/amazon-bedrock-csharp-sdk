namespace AmazonBedrock.Requests.AsyncInvoke;

/// <summary>
/// The inputs of the GetAsyncInvoke operation.
/// </summary>
public sealed record GetAsyncInvokeRequest
{
    /// <summary>
    /// The invocation's ARN.
    /// </summary>
    public required string InvocationArn { get; init; }
}
