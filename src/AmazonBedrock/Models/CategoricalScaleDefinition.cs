using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CategoricalScaleDefinition
{
    /// <summary>
    /// The description that explains what this categorical rating represents and when it should be used.
    /// </summary>
    [JsonPropertyName("definition")]
    public required string Definition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The label or name of this categorical rating option.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
