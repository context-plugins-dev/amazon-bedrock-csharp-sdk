using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConverseTokensRequest
{
    /// <summary>
    /// An array of messages to count tokens for.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("messages")]
    public IReadOnlyList<MessageAmazonBedrockOperationsApi>? Messages { get; init; }

    /// <summary>
    /// The system content blocks to count tokens for. System content provides instructions or context to the model about how it should behave or respond. The token count will include any system content provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("system")]
    public IReadOnlyList<SystemContentBlock>? System { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolConfig")]
    public ToolConfiguration? ToolConfig { get; init; }

    /// <summary>
    /// The additionalModelRequestFields of Converse input request to count tokens for. Use this field when you want to pass additional parameters that the model supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelRequestFields")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalModelRequestFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConverseTokensRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Messages.ValueEquals(other.Messages)
            && System.ValueEquals(other.System)
            && ToolConfig.ValueEquals(other.ToolConfig)
            && AdditionalModelRequestFields.ValueEquals(other.AdditionalModelRequestFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Messages);
        hash.AddValue(System);
        hash.AddValue(ToolConfig);
        hash.AddValue(AdditionalModelRequestFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
