namespace AmazonBedrock.Requests.OnlineEvaluationConfigs;

/// <summary>
/// The inputs of the GetOnlineEvaluationConfig operation.
/// </summary>
public sealed record GetOnlineEvaluationConfigRequest
{
    /// <summary>
    /// The unique identifier of the online evaluation configuration to retrieve.
    /// </summary>
    public required string OnlineEvaluationConfigId { get; init; }
}
