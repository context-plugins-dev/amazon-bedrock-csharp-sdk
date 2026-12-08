using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record KinesisResource
{
    /// <summary>
    /// ARN of the Kinesis Data Stream.
    /// </summary>
    [JsonPropertyName("dataStreamArn")]
    public required string DataStreamArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Content configurations for stream delivery.
    /// </summary>
    [JsonPropertyName("contentConfigurations")]
    public required IReadOnlyList<ContentConfiguration> ContentConfigurations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(KinesisResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DataStreamArn.ValueEquals(other.DataStreamArn)
            && ContentConfigurations.ValueEquals(other.ContentConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DataStreamArn);
        hash.AddValue(ContentConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
