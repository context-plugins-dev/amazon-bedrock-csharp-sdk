using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record HarnessContentBlockDelta
{
    /// <summary>
    /// A text delta.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolUse")]
    public HarnessToolUseBlockDelta? ToolUse { get; init; }

    /// <summary>
    /// A tool result delta.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolResult")]
    public IReadOnlyList<HarnessToolResultBlockDelta>? ToolResult { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasoningContent")]
    public HarnessReasoningContentBlockDelta? ReasoningContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolResultMetadata")]
    public HarnessToolResultMetadataBlockDelta? ToolResultMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessContentBlockDelta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && ToolUse.ValueEquals(other.ToolUse)
            && ToolResult.ValueEquals(other.ToolResult)
            && ReasoningContent.ValueEquals(other.ReasoningContent)
            && ToolResultMetadata.ValueEquals(other.ToolResultMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(ToolUse);
        hash.AddValue(ToolResult);
        hash.AddValue(ReasoningContent);
        hash.AddValue(ToolResultMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
