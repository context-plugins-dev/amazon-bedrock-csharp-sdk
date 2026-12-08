using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the RetrieveAndGenerate operation.
/// </summary>
public sealed record RetrieveAndGenerateOperationRequest
{
    public RetrieveAndGenerateRequest? Body { get; init; }
}
