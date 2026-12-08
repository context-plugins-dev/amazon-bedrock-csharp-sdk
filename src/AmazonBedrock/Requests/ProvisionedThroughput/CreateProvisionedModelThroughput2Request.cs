using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ProvisionedThroughput;

/// <summary>
/// The inputs of the CreateProvisionedModelThroughput2 operation.
/// </summary>
public sealed record CreateProvisionedModelThroughput2Request
{
    public ProvisionedModelThroughputRequest? Body { get; init; }
}
