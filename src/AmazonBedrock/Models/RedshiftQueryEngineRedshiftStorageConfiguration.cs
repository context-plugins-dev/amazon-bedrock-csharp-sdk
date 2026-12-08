using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RedshiftQueryEngineRedshiftStorageConfiguration
{
    /// <summary>
    /// The name of the Amazon Redshift database.
    /// </summary>
    [JsonPropertyName("databaseName")]
    public required string DatabaseName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
