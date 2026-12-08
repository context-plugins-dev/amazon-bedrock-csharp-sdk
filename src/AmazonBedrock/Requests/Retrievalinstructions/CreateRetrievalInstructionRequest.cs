using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Retrievalinstructions;

/// <summary>
/// The inputs of the CreateRetrievalInstruction operation.
/// </summary>
public sealed record CreateRetrievalInstructionRequest
{
    public RetrievalinstructionsRequest? Body { get; init; }
}
