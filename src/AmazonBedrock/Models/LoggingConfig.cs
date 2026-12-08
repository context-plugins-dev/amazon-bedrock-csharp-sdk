using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LoggingConfig
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudWatchConfig")]
    public CloudWatchConfig? CloudWatchConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Config")]
    public S3Config? S3Config { get; init; }

    /// <summary>
    /// Set to include text data in the log delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("textDataDeliveryEnabled")]
    public bool? TextDataDeliveryEnabled { get; init; }

    /// <summary>
    /// Set to include image data in the log delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageDataDeliveryEnabled")]
    public bool? ImageDataDeliveryEnabled { get; init; }

    /// <summary>
    /// Set to include embeddings data in the log delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("embeddingDataDeliveryEnabled")]
    public bool? EmbeddingDataDeliveryEnabled { get; init; }

    /// <summary>
    /// Set to include video data in the log delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("videoDataDeliveryEnabled")]
    public bool? VideoDataDeliveryEnabled { get; init; }

    /// <summary>
    /// Set to include audio data in the log delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audioDataDeliveryEnabled")]
    public bool? AudioDataDeliveryEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
