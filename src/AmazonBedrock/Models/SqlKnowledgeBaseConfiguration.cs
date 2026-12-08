using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SqlKnowledgeBaseConfiguration
{
    /// <summary>
    /// The type of SQL database to connect to the knowledge base.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "REDSHIFT";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redshiftConfiguration")]
    public RedshiftConfiguration? RedshiftConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
