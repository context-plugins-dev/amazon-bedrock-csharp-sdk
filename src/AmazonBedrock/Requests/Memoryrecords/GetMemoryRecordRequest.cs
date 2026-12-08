namespace AmazonBedrock.Requests.Memoryrecords;

/// <summary>
/// The inputs of the GetMemoryRecord operation.
/// </summary>
public sealed record GetMemoryRecordRequest
{
    /// <summary>
    /// The identifier of the AgentCore Memory resource containing the memory record.
    /// </summary>
    public required string MemoryId { get; init; }

    /// <summary>
    /// The identifier of the memory record to retrieve.
    /// </summary>
    public required string MemoryRecordId { get; init; }

    /// <summary>
    /// The namespace of the memory record to retrieve. This value is used for IAM condition key authorization.
    /// </summary>
    public string? Namespace { get; init; }
}
