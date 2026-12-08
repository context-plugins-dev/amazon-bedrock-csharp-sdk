using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.ProvisionedModelThroughput;

/// <summary>
/// The inputs of the UpdateProvisionedModelThroughput operation.
/// </summary>
public sealed record UpdateProvisionedModelThroughputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or name of the Provisioned Throughput to update.
    /// </summary>
    public required string ProvisionedModelId { get; init; }

    public ProvisionedModelThroughputRequestUpdateProvisionedModelThroughput? Body { get; init; }
}
