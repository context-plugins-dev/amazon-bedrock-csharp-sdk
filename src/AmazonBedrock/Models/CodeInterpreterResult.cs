using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CodeInterpreterResult
{
    /// <summary>
    /// The textual content of the execution result. This includes standard output from the code execution, such as print statements, console output, and text representations of results.
    /// </summary>
    [JsonPropertyName("content")]
    public required IReadOnlyList<BedrockAgentcoreContentBlock> Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("structuredContent")]
    public ToolResultStructuredContent? StructuredContent { get; init; }

    /// <summary>
    /// Indicates whether the result represents an error. If true, the content contains error messages or exception information. If false, the content contains successful execution results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isError")]
    public bool? IsError { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeInterpreterResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Content.ValueEquals(other.Content)
            && StructuredContent.ValueEquals(other.StructuredContent)
            && IsError.ValueEquals(other.IsError)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Content);
        hash.AddValue(StructuredContent);
        hash.AddValue(IsError);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
