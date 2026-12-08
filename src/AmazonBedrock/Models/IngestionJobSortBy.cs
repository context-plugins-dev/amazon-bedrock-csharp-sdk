using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record IngestionJobSortBy
{
    /// <summary>
    /// The name of field or attribute to apply sorting of data.
    /// </summary>
    [JsonPropertyName("attribute")]
    public required AttributeEnum Attribute
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The order for sorting the data.
    /// </summary>
    [JsonPropertyName("order")]
    public required Order Order
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
