using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the SearchRegistryRecords operation.
/// </summary>
public sealed record SearchRegistryRecordsRequest
{
    public RegistryRecordsSearchRequest? Body { get; init; }
}
