using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RedshiftQueryEngineStorageConfiguration
{
    /// <summary>
    /// The data storage service to use.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRedshiftQueryEngineStorageConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsDataCatalogConfiguration")]
    public RedshiftQueryEngineAwsDataCatalogStorageConfiguration? AwsDataCatalogConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redshiftConfiguration")]
    public RedshiftQueryEngineRedshiftStorageConfiguration? RedshiftConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
