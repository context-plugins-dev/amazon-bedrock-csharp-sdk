using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record UpdateGatewayRuleResponse
{
    /// <summary>
    /// The unique identifier of the gateway rule.
    /// </summary>
    [JsonPropertyName("ruleId")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the gateway that the rule belongs to.
    /// </summary>
    [JsonPropertyName("gatewayArn")]
    public required string GatewayArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The priority of the rule. Rules are evaluated in order of priority, with lower numbers evaluated first.
    /// </summary>
    [JsonPropertyName("priority")]
    public required int Priority { get; init; }

    /// <summary>
    /// The conditions that must be met for the rule to apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<Condition>? Conditions { get; init; }

    /// <summary>
    /// The actions to take when the rule conditions are met.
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

    /// <summary>
    /// The timestamp when the rule was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The current status of the rule.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockRulesApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("system")]
    public SystemManagedBlock? System { get; init; }

    /// <summary>
    /// The timestamp when the rule was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateGatewayRuleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleId.ValueEquals(other.RuleId)
            && GatewayArn.ValueEquals(other.GatewayArn)
            && Priority.ValueEquals(other.Priority)
            && Conditions.ValueEquals(other.Conditions)
            && Actions.ValueEquals(other.Actions)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Status.ValueEquals(other.Status)
            && System.ValueEquals(other.System)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleId);
        hash.AddValue(GatewayArn);
        hash.AddValue(Priority);
        hash.AddValue(Conditions);
        hash.AddValue(Actions);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(Status);
        hash.AddValue(System);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
