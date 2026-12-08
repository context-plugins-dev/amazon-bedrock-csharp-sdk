using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GatewaysRulesRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier to ensure that the API request completes no more than one time. If you don't specify this field, a value is randomly generated for you. If this token matches a previous request, the service ignores the request, but doesn't return an error. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The priority of the rule. Rules are evaluated in order of priority, with lower numbers evaluated first. Must be between 1 and 1,000,000.
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The conditions that must be met for the rule to apply. Conditions can match on principals (IAM ARNs) or request paths.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<Condition>? Conditions { get; init; }

    /// <summary>
    /// The actions to take when the rule conditions are met. Actions can route to a specific target or apply a configuration bundle override.
    /// </summary>
    [JsonPropertyName("actions")]
    public required IReadOnlyList<ActionAmazonBedrockRulesApi> Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the gateway rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GatewaysRulesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && Priority.ValueEquals(other.Priority)
            && Conditions.ValueEquals(other.Conditions)
            && Actions.ValueEquals(other.Actions)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(Priority);
        hash.AddValue(Conditions);
        hash.AddValue(Actions);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
