using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record DataSourceConfiguration
{
    /// <summary>
    /// The type of data source.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeAmazonBedrockDataSourcesApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("managedKnowledgeBaseConnectorConfiguration")]
    public ManagedKnowledgeBaseConnectorConfiguration? ManagedKnowledgeBaseConnectorConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3Configuration")]
    public S3DataSourceConfiguration? S3Configuration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webConfiguration")]
    public WebDataSourceConfiguration? WebConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confluenceConfiguration")]
    public ConfluenceDataSourceConfiguration? ConfluenceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("salesforceConfiguration")]
    public SalesforceDataSourceConfiguration? SalesforceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharePointConfiguration")]
    public SharePointDataSourceConfiguration? SharePointConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
