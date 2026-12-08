using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SharePointDataSourceConfiguration
{
    [JsonPropertyName("sourceConfiguration")]
    public required SharePointSourceConfiguration SourceConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crawlerConfiguration")]
    public SharePointCrawlerConfiguration? CrawlerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
