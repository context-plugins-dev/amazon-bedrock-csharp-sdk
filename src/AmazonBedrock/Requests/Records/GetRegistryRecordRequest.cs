namespace AmazonBedrock.Requests.Records;

/// <summary>
/// The inputs of the GetRegistryRecord operation.
/// </summary>
public sealed record GetRegistryRecordRequest
{
    /// <summary>
    /// The identifier of the registry containing the record. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }

    /// <summary>
    /// The identifier of the registry record to retrieve. You can specify either the Amazon Resource Name (ARN) or the ID of the record.
    /// </summary>
    public required string RecordId { get; init; }
}
