using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the Rerank operation.
/// </summary>
public sealed record RerankOperationRequest
{
    public RerankRequest? Body { get; init; }
}
