namespace AmazonBedrock.Requests.ProvisionedModelThroughput;

/// <summary>
/// The inputs of the DeleteProvisionedModelThroughput operation.
/// </summary>
public sealed record DeleteProvisionedModelThroughputRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or name of the Provisioned Throughput.
    /// </summary>
    public required string ProvisionedModelId { get; init; }
}
