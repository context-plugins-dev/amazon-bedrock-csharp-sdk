using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record HarnessToolResultBlock
{
    /// <summary>
    /// The tool use ID that this result corresponds to.
    /// </summary>
    [JsonPropertyName("toolUseId")]
    public required string ToolUseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The content of the tool result.
    /// </summary>
    [JsonPropertyName("content")]
    public required IReadOnlyList<HarnessToolResultContentBlock> Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the tool execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusSuccess? Status { get; init; }

    /// <summary>
    /// The type of tool use that produced this result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeHarnessToolResultBlock? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessToolResultBlock? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ToolUseId.ValueEquals(other.ToolUseId)
            && Content.ValueEquals(other.Content)
            && Status.ValueEquals(other.Status)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ToolUseId);
        hash.AddValue(Content);
        hash.AddValue(Status);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
