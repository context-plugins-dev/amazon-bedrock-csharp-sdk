using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Records;

/// <summary>
/// The inputs of the CreateRegistryRecord operation.
/// </summary>
public sealed record CreateRegistryRecordRequest
{
    /// <summary>
    /// The identifier of the registry where the record will be created. You can specify either the Amazon Resource Name (ARN) or the ID of the registry.
    /// </summary>
    public required string RegistryId { get; init; }

    public RegistriesRecordsRequest? Body { get; init; }
}
