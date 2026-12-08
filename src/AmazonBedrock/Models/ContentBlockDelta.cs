using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record ContentBlockDelta
{
    /// <summary>
    /// The content text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolUse")]
    public ToolUseBlockDelta? ToolUse { get; init; }

    /// <summary>
    /// An incremental update that contains the results from a tool call.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("toolResult")]
    public IReadOnlyList<ToolResultBlockDelta>? ToolResult { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasoningContent")]
    public ReasoningContentBlockDelta? ReasoningContent { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("citation")]
    public CitationsDelta? Citation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public ImageBlockDelta? Image { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContentBlockDelta? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && ToolUse.ValueEquals(other.ToolUse)
            && ToolResult.ValueEquals(other.ToolResult)
            && ReasoningContent.ValueEquals(other.ReasoningContent)
            && Citation.ValueEquals(other.Citation)
            && Image.ValueEquals(other.Image)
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
        hash.AddValue(Citation);
        hash.AddValue(Image);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
