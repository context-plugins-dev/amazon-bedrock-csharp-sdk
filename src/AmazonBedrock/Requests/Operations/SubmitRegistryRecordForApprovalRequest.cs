namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the SubmitRegistryRecordForApproval operation.
/// </summary>
public sealed record SubmitRegistryRecordForApprovalRequest
{
    /// <summary>
    /// The identifier of the registry containing the record. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }

    /// <summary>
    /// The identifier of the registry record to submit for approval. You can specify either the Amazon Resource Name (ARN) or the ID of the record.
    /// </summary>
    public required string RecordId { get; init; }
}
