using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record BedrockEmbeddingModelConfiguration
{
    /// <summary>
    /// The dimensions details for the vector configuration used on the Bedrock embeddings model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dimensions")]
    public int? Dimensions { get; init; }

    /// <summary>
    /// The data type for the vectors when using a model to convert text into vector embeddings. The model must support the specified data type for vector embeddings. Floating-point (float32) is the default data type, and is supported by most models for vector embeddings. See Supported embeddings models for information on the available models and their vector data types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddingDataType")]
    public EmbeddingDataType? EmbeddingDataType { get; init; }

    /// <summary>
    /// Configuration settings for processing audio content in multimodal knowledge bases. This field is deprecated. Use modelConfiguration instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audio")]
    public IReadOnlyList<AudioConfiguration>? Audio { get; init; }

    /// <summary>
    /// Configuration settings for processing video content in multimodal knowledge bases. This field is deprecated. Use modelConfiguration instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("video")]
    public IReadOnlyList<VideoConfiguration>? Video { get; init; }

    /// <summary>
    /// Model-specific configuration for the embedding model, provided as a JSON object. Use this field to specify settings that apply to the embedding model that you selected, such as how audio and video files are divided into segments. The fields that this object accepts depend on the embedding model. For the settings that each model accepts, see the documentation for that model. For an example of a CreateKnowledgeBase request that uses this field to configure a multimodal embedding model, see the Examples section of CreateKnowledgeBase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelConfiguration")]
    public IReadOnlyDictionary<string, JsonElement>? ModelConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockEmbeddingModelConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Dimensions.ValueEquals(other.Dimensions)
            && EmbeddingDataType.ValueEquals(other.EmbeddingDataType)
            && Audio.ValueEquals(other.Audio)
            && Video.ValueEquals(other.Video)
            && ModelConfiguration.ValueEquals(other.ModelConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Dimensions);
        hash.AddValue(EmbeddingDataType);
        hash.AddValue(Audio);
        hash.AddValue(Video);
        hash.AddValue(ModelConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
