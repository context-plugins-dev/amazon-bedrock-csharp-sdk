using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the PutAccountDataRetention operation.
/// </summary>
public sealed record PutAccountDataRetentionRequest
{
    public DataRetentionRequest? Body { get; init; }
}
