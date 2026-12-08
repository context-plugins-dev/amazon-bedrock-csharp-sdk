using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Rules;

/// <summary>
/// The inputs of the CreateGatewayRule operation.
/// </summary>
public sealed record CreateGatewayRuleRequest
{
    /// <summary>
    /// The identifier of the gateway to create a rule for.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    public GatewaysRulesRequest? Body { get; init; }
}
