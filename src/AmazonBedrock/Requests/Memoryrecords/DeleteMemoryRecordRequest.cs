namespace AmazonBedrock.Requests.Memoryrecords;

/// <summary>
/// The inputs of the DeleteMemoryRecord operation.
/// </summary>
public sealed record DeleteMemoryRecordRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource from which to delete the memory record.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The identifier of the memory record to delete.
    /// </summary>
    public required string MemoryRecordId { get; init; }

    /// <summary>
    /// The namespace of the memory record to delete. This value is used for IAM condition key authorization.
    /// </summary>
    public string? Namespace { get; init; }
}
