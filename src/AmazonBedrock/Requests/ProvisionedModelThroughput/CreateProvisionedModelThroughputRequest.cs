using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ProvisionedModelThroughput;

/// <summary>
/// The inputs of the CreateProvisionedModelThroughput operation.
/// </summary>
public sealed record CreateProvisionedModelThroughputRequest
{
    public ProvisionedModelThroughputRequest? Body { get; init; }
}
