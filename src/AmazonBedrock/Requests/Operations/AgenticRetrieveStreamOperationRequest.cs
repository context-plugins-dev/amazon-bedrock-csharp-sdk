using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the AgenticRetrieveStream operation.
/// </summary>
public sealed record AgenticRetrieveStreamOperationRequest
{
    public AgenticRetrieveStreamRequest? Body { get; init; }
}
