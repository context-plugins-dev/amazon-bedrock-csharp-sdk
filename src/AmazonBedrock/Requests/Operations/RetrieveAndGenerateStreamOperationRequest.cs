using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the RetrieveAndGenerateStream operation.
/// </summary>
public sealed record RetrieveAndGenerateStreamOperationRequest
{
    public RetrieveAndGenerateStreamRequest? Body { get; init; }
}
