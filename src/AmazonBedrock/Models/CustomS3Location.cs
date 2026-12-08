using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CustomS3Location
{
    /// <summary>
    /// The S3 URI of the file containing the content to ingest.
    /// </summary>
    [JsonPropertyName("uri")]
    public required string Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the Amazon Web Services account that owns the S3 bucket containing the content to ingest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketOwnerAccountId")]
    public string? BucketOwnerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
