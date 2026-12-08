using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SalesforceDataSourceConfiguration
{
    [JsonPropertyName("sourceConfiguration")]
    public required SalesforceSourceConfiguration SourceConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crawlerConfiguration")]
    public SalesforceCrawlerConfiguration? CrawlerConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
