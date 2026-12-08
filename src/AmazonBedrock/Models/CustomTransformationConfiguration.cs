using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record CustomTransformationConfiguration
{
    [JsonPropertyName("intermediateStorage")]
    public required IntermediateStorage IntermediateStorage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A Lambda function that processes documents.
    /// </summary>
    [JsonPropertyName("transformations")]
    public required IReadOnlyList<Transformation> Transformations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomTransformationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntermediateStorage.ValueEquals(other.IntermediateStorage)
            && Transformations.ValueEquals(other.Transformations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntermediateStorage);
        hash.AddValue(Transformations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
