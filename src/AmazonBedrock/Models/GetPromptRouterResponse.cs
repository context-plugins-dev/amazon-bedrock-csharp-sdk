using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetPromptRouterResponse
{
    /// <summary>
    /// The router's name.
    /// </summary>
    [JsonPropertyName("promptRouterName")]
    public required string PromptRouterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("routingCriteria")]
    public required RoutingCriteria RoutingCriteria
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The router's description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// When the router was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// When the router was updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The prompt router's ARN
    /// </summary>
    [JsonPropertyName("promptRouterArn")]
    public required string PromptRouterArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The router's models.
    /// </summary>
    [JsonPropertyName("models")]
    public required IReadOnlyList<PromptRouterTargetModel> Models
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("fallbackModel")]
    public required PromptRouterTargetModel FallbackModel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The router's status.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; } = "AVAILABLE";

    /// <summary>
    /// The router's type.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonBedrockPromptRoutersApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPromptRouterResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PromptRouterName.ValueEquals(other.PromptRouterName)
            && RoutingCriteria.ValueEquals(other.RoutingCriteria)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && PromptRouterArn.ValueEquals(other.PromptRouterArn)
            && Models.ValueEquals(other.Models)
            && FallbackModel.ValueEquals(other.FallbackModel)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PromptRouterName);
        hash.AddValue(RoutingCriteria);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(PromptRouterArn);
        hash.AddValue(Models);
        hash.AddValue(FallbackModel);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
