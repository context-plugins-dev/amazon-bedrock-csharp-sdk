using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Retrievalinstructions;

/// <summary>
/// The inputs of the UpdateRetrievalInstruction operation.
/// </summary>
public sealed record UpdateRetrievalInstructionRequest
{
    /// <summary>
    /// The identifier of the retrieval instruction to update.
    /// </summary>
    public required string RetrievalInstructionId { get; init; }

    public RetrievalinstructionsRequestUpdateRetrievalInstruction? Body { get; init; }
}
