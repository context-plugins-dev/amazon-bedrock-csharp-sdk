using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record TokenExchangeGrantTypeConfigType
{
    /// <summary>
    /// The content type for the actor token in the token exchange.
    /// </summary>
    [JsonPropertyName("actorTokenContent")]
    public required ActorTokenContent ActorTokenContent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The scopes for the actor token. Only valid when actorTokenContent is M2M.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actorTokenScopes")]
    public IReadOnlyList<string>? ActorTokenScopes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TokenExchangeGrantTypeConfigType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActorTokenContent.ValueEquals(other.ActorTokenContent)
            && ActorTokenScopes.ValueEquals(other.ActorTokenScopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActorTokenContent);
        hash.AddValue(ActorTokenScopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
