using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeVectorSearchBedrockRerankingModelConfiguration
{
    /// <summary>
    /// The ARN of the reranker model to use.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A JSON object whose keys are request fields for the model and whose values are values for those fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, JsonElement>>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeVectorSearchBedrockRerankingModelConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelArn.ValueEquals(other.ModelArn)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelArn);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
