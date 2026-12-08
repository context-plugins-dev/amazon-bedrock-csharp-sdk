using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record S3DataSourceConfiguration
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the S3 bucket that contains your data.
    /// </summary>
    [JsonPropertyName("bucketArn")]
    public required string BucketArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of S3 prefixes to include certain files or content. For more information, see Organizing objects using prefixes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inclusionPrefixes")]
    public IReadOnlyList<string>? InclusionPrefixes { get; init; }

    /// <summary>
    /// The account ID for the owner of the S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketOwnerAccountId")]
    public string? BucketOwnerAccountId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(S3DataSourceConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BucketArn.ValueEquals(other.BucketArn)
            && InclusionPrefixes.ValueEquals(other.InclusionPrefixes)
            && BucketOwnerAccountId.ValueEquals(other.BucketOwnerAccountId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BucketArn);
        hash.AddValue(InclusionPrefixes);
        hash.AddValue(BucketOwnerAccountId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
