using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Versions;

/// <summary>
/// The inputs of the CreateRetrievalInstructionVersion operation.
/// </summary>
public sealed record CreateRetrievalInstructionVersionRequest
{
    /// <summary>
    /// The identifier of the retrieval instruction to version.
    /// </summary>
    public required string RetrievalInstructionId { get; init; }

    public RetrievalinstructionsVersionsRequest? Body { get; init; }
}
