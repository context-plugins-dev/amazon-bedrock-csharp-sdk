using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeMessage
{
    /// <summary>
    /// The message's role.
    /// </summary>
    [JsonPropertyName("role")]
    public required Role Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The message's content.
    /// </summary>
    [JsonPropertyName("content")]
    public required IReadOnlyList<BedrockAgentRuntimeContentBlock> Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Role.ValueEquals(other.Role)
            && Content.ValueEquals(other.Content)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Role);
        hash.AddValue(Content);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
