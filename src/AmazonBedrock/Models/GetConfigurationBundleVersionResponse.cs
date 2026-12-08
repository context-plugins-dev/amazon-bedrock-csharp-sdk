using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record GetConfigurationBundleVersionResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleArn")]
    public required string BundleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleId")]
    public required string BundleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the configuration bundle.
    /// </summary>
    [JsonPropertyName("bundleName")]
    public required string BundleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the configuration bundle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The version identifier of this configuration bundle version.
    /// </summary>
    [JsonPropertyName("versionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map of component identifiers to their configurations for this version.
    /// </summary>
    [JsonPropertyName("components")]
    public required IReadOnlyDictionary<string, ComponentConfiguration> Components
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lineageMetadata")]
    public VersionLineageMetadata? LineageMetadata { get; init; }

    /// <summary>
    /// The timestamp when the configuration bundle was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when this specific version was created.
    /// </summary>
    [JsonPropertyName("versionCreatedAt")]
    public required string VersionCreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// KMS key ARN used to encrypt component configurations, if CMK was provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetConfigurationBundleVersionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BundleArn.ValueEquals(other.BundleArn)
            && BundleId.ValueEquals(other.BundleId)
            && BundleName.ValueEquals(other.BundleName)
            && Description.ValueEquals(other.Description)
            && VersionId.ValueEquals(other.VersionId)
            && Components.ValueEquals(other.Components)
            && LineageMetadata.ValueEquals(other.LineageMetadata)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && VersionCreatedAt.ValueEquals(other.VersionCreatedAt)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BundleArn);
        hash.AddValue(BundleId);
        hash.AddValue(BundleName);
        hash.AddValue(Description);
        hash.AddValue(VersionId);
        hash.AddValue(Components);
        hash.AddValue(LineageMetadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(VersionCreatedAt);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
