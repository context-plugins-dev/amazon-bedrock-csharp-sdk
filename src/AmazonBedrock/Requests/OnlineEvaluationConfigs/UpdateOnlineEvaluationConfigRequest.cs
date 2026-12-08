using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.OnlineEvaluationConfigs;

/// <summary>
/// The inputs of the UpdateOnlineEvaluationConfig operation.
/// </summary>
public sealed record UpdateOnlineEvaluationConfigRequest
{
    /// <summary>
    /// The unique identifier of the online evaluation configuration to update.
    /// </summary>
    public required string OnlineEvaluationConfigId { get; init; }

    public OnlineEvaluationConfigsRequest? Body { get; init; }
}
