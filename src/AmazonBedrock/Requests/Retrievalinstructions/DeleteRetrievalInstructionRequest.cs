namespace AmazonBedrock.Requests.Retrievalinstructions;

/// <summary>
/// The inputs of the DeleteRetrievalInstruction operation.
/// </summary>
public sealed record DeleteRetrievalInstructionRequest
{
    /// <summary>
    /// The identifier of the retrieval instruction to delete.
    /// </summary>
    public required string RetrievalInstructionId { get; init; }

    /// <summary>
    /// The version to delete. Omit this field to delete the retrieval instruction itself, which you can do only when it has no versions; while any version exists the service rejects the request with ConflictException. You cannot delete DRAFT on its own; deleting the retrieval instruction removes it.
    /// </summary>
    public string? RetrievalInstructionVersion { get; init; }
}
