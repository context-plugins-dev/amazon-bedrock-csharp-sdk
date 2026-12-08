using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record InvokeDataAutomationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputConfiguration")]
    public BedrockDataAutomationRuntimeOutputConfiguration? OutputConfiguration { get; init; }

    /// <summary>
    /// Detected semantic modality
    /// </summary>
    [JsonPropertyName("semanticModality")]
    public required SemanticModality SemanticModality
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of outputs for each logical sub-doc
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputSegments")]
    public IReadOnlyList<OutputSegment>? OutputSegments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InvokeDataAutomationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutputConfiguration.ValueEquals(other.OutputConfiguration)
            && SemanticModality.ValueEquals(other.SemanticModality)
            && OutputSegments.ValueEquals(other.OutputSegments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutputConfiguration);
        hash.AddValue(SemanticModality);
        hash.AddValue(OutputSegments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
