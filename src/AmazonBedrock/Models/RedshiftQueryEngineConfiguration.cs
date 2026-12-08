using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RedshiftQueryEngineConfiguration
{
    /// <summary>
    /// The type of query engine.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRedshiftQueryEngineConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverlessConfiguration")]
    public RedshiftServerlessConfiguration? ServerlessConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provisionedConfiguration")]
    public RedshiftProvisionedConfiguration? ProvisionedConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
