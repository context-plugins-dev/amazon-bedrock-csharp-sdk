using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RedshiftProvisionedAuthConfiguration
{
    /// <summary>
    /// The type of authentication to use.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRedshiftProvisionedAuthConfiguration Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database username for authentication to an Amazon Redshift provisioned data warehouse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("databaseUser")]
    public string? DatabaseUser { get; init; }

    /// <summary>
    /// The ARN of an Secrets Manager secret for authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usernamePasswordSecretArn")]
    public string? UsernamePasswordSecretArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
