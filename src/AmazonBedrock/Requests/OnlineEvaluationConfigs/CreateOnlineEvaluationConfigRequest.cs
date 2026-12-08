using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.OnlineEvaluationConfigs;

/// <summary>
/// The inputs of the CreateOnlineEvaluationConfig operation.
/// </summary>
public sealed record CreateOnlineEvaluationConfigRequest
{
    public OnlineEvaluationConfigsCreateRequest? Body { get; init; }
}
