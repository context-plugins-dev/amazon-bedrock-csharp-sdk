using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MetadataConfiguration
{
    /// <summary>
    /// The name of the custom metadata field.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The data type of the custom metadata field. Valid values are STRING and STRING_LIST.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeMetadataConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether the custom metadata field is searchable. Valid values: ENABLED – The field is searchable. DISABLED – The field is not searchable.
    /// </summary>
    [JsonPropertyName("searchability")]
    public required Searchability Searchability
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
