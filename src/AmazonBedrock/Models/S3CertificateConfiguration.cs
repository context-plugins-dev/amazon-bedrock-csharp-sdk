using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record S3CertificateConfiguration
{
    /// <summary>
    /// The URI of the Amazon S3 object that contains the PEM-encoded certificate.
    /// </summary>
    [JsonPropertyName("uri")]
    public required string Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account ID of the Amazon S3 bucket owner. This ID is used for cross-account access to the bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketOwnerAccountId")]
    public string? BucketOwnerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
