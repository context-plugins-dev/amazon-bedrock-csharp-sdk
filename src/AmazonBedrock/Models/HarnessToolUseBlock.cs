using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record HarnessToolUseBlock
{
    /// <summary>
    /// The name of the tool to call.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique ID of this tool use.
    /// </summary>
    [JsonPropertyName("toolUseId")]
    public required string ToolUseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON input to pass to the tool.
    /// </summary>
    [JsonPropertyName("input")]
    public required IReadOnlyDictionary<string, JsonElement> Input
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The type of tool use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeToolUse? Type { get; init; }

    /// <summary>
    /// The name of the MCP server providing this tool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverName")]
    public string? ServerName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HarnessToolUseBlock? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ToolUseId.ValueEquals(other.ToolUseId)
            && Input.ValueEquals(other.Input)
            && Type.ValueEquals(other.Type)
            && ServerName.ValueEquals(other.ServerName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ToolUseId);
        hash.AddValue(Input);
        hash.AddValue(Type);
        hash.AddValue(ServerName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
