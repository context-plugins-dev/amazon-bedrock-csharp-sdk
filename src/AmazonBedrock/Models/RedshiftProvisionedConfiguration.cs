using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RedshiftProvisionedConfiguration
{
    /// <summary>
    /// The ID of the Amazon Redshift cluster.
    /// </summary>
    [JsonPropertyName("clusterIdentifier")]
    public required string ClusterIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authConfiguration")]
    public required RedshiftProvisionedAuthConfiguration AuthConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
