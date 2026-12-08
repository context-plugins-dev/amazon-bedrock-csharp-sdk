using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the CountTokens operation.
/// </summary>
public sealed record CountTokensRequest
{
    /// <summary>
    /// The unique identifier or ARN of the foundation model to use for token counting. Each model processes tokens differently, so the token count is specific to the model you specify.
    /// </summary>
    public required string ModelId { get; init; }

    public ModelCountTokensRequest? Body { get; init; }
}
