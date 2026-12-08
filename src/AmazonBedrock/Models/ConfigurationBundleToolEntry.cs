using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ConfigurationBundleToolEntry
{
    /// <summary>
    /// The name of the tool.
    /// </summary>
    [JsonPropertyName("toolName")]
    public required string ToolName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON path within the configuration bundle's components that contains the tool description.
    /// </summary>
    [JsonPropertyName("toolDescriptionJsonPath")]
    public required string ToolDescriptionJsonPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
