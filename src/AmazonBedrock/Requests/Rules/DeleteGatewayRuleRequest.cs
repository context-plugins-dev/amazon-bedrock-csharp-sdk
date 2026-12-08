namespace AmazonBedrock.Requests.Rules;

/// <summary>
/// The inputs of the DeleteGatewayRule operation.
/// </summary>
public sealed record DeleteGatewayRuleRequest
{
    /// <summary>
    /// The identifier of the gateway containing the rule.
    /// </summary>
    public required string GatewayIdentifier { get; init; }

    /// <summary>
    /// The unique identifier of the rule to delete.
    /// </summary>
    public required string RuleId { get; init; }
}
