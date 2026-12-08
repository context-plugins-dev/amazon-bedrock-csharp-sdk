namespace AmazonBedrock.Requests.Rules;

/// <summary>
/// The inputs of the GetGatewayRule operation.
/// </summary>
public sealed record GetGatewayRuleRequest
{
    /// <summary>
    /// The identifier of the gateway containing the rule.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the rule to retrieve.
    /// </summary>
    public required string RuleId { get; init; }
}
