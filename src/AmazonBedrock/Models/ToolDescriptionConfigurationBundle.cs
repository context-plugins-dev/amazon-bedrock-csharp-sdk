using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ToolDescriptionConfigurationBundle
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
    /// The version identifier of the configuration bundle.
    /// </summary>
    [JsonPropertyName("versionId")]
    public required string VersionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of tool entries mapping tool names to their JSON paths within the bundle.
    /// </summary>
    [JsonPropertyName("tools")]
    public required IReadOnlyList<ConfigurationBundleToolEntry> Tools
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ToolDescriptionConfigurationBundle? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BundleArn.ValueEquals(other.BundleArn)
            && VersionId.ValueEquals(other.VersionId)
            && Tools.ValueEquals(other.Tools)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BundleArn);
        hash.AddValue(VersionId);
        hash.AddValue(Tools);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
