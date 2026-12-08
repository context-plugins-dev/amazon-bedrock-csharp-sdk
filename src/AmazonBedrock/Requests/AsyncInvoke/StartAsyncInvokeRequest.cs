using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.AsyncInvoke;

/// <summary>
/// The inputs of the StartAsyncInvoke operation.
/// </summary>
public sealed record StartAsyncInvokeRequest
{
    public AsyncInvokeRequest? Body { get; init; }
}
