using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the UpdateRegistryRecordStatus operation.
/// </summary>
public sealed record UpdateRegistryRecordStatusRequest
{
    /// <summary>
    /// The identifier of the registry containing the record. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }

    /// <summary>
    /// The identifier of the registry record to update the status for. You can specify either the Amazon Resource Name (ARN) or the ID of the record.
    /// </summary>
    public required string RecordId { get; init; }

    public RegistriesRecordsStatusRequest? Body { get; init; }
}
