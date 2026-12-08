using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record AutomatedReasoningPolicyBuildStep
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("context")]
    public required AutomatedReasoningPolicyBuildStepContext Context
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorElement")]
    public AutomatedReasoningPolicyDefinitionElement? PriorElement { get; init; }

    /// <summary>
    /// A list of messages generated during this build step, including informational messages, warnings, and error details.
    /// </summary>
    [JsonPropertyName("messages")]
    public required IReadOnlyList<AutomatedReasoningPolicyBuildStepMessage> Messages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutomatedReasoningPolicyBuildStep? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Context.ValueEquals(other.Context)
            && PriorElement.ValueEquals(other.PriorElement)
            && Messages.ValueEquals(other.Messages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Context);
        hash.AddValue(PriorElement);
        hash.AddValue(Messages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
