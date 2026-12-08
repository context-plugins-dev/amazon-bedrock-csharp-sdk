using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentRuntimeExternalSourcesRetrieveAndGenerateConfiguration
{
    /// <summary>
    /// The model Amazon Resource Name (ARN) for the external source wrapper object in the retrieveAndGenerate function.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The document for the external source wrapper object in the retrieveAndGenerate function.
    /// </summary>
    [JsonPropertyName("sources")]
    public required IReadOnlyList<ExternalSource> Sources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generationConfiguration")]
    public BedrockAgentRuntimeExternalSourcesGenerationConfiguration? GenerationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentRuntimeExternalSourcesRetrieveAndGenerateConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ModelArn.ValueEquals(other.ModelArn)
            && Sources.ValueEquals(other.Sources)
            && GenerationConfiguration.ValueEquals(other.GenerationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ModelArn);
        hash.AddValue(Sources);
        hash.AddValue(GenerationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
