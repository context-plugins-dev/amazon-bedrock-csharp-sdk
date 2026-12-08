namespace AmazonBedrock.Requests.Retrievalinstructions;

/// <summary>
/// The inputs of the GetRetrievalInstruction operation.
/// </summary>
public sealed record GetRetrievalInstructionRequest
{
    /// <summary>
    /// The identifier of the retrieval instruction to get.
    /// </summary>
    public required string RetrievalInstructionId { get; init; }

    /// <summary>
    /// The version to return: a version number, or DRAFT for the retrieval instruction's current reviewed content. When omitted, DRAFT is used. This default is permanent: omitting retrievalInstructionVersion will never resolve to a numbered version.
    /// </summary>
    public string? RetrievalInstructionVersion { get; init; }
}
