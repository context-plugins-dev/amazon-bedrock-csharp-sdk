namespace AmazonBedrock.Requests.OnlineEvaluationConfigs;

/// <summary>
/// The inputs of the DeleteOnlineEvaluationConfig operation.
/// </summary>
public sealed record DeleteOnlineEvaluationConfigRequest
{
    /// <summary>
    /// The unique identifier of the online evaluation configuration to delete.
    /// </summary>
    public required string OnlineEvaluationConfigId { get; init; }
}
