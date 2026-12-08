using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Rules;

/// <summary>
/// The inputs of the UpdateGatewayRule operation.
/// </summary>
public sealed record UpdateGatewayRuleRequest
{
    /// <summary>
    /// The identifier of the gateway containing the rule.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the rule to update.
    /// </summary>
    public required string RuleId { get; init; }

    public GatewaysRulesRequestUpdateGatewayRule? Body { get; init; }
}
