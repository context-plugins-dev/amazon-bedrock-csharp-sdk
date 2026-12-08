using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GenerateQuery operation.
/// </summary>
public sealed record GenerateQueryOperationRequest
{
    public GenerateQueryRequest? Body { get; init; }
}
