using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GuardrailChecksInvokeRequest
{
    /// <summary>
    /// The messages to evaluate against the specified guardrail checks. Each message includes a role and one or more content blocks.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<GuardrailChecksMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("checks")]
    public required GuardrailChecksConfig Checks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GuardrailChecksInvokeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Messages.ValueEquals(other.Messages)
            && Checks.ValueEquals(other.Checks)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Messages);
        hash.AddValue(Checks);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
