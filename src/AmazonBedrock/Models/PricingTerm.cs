using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PricingTerm
{
    /// <summary>
    /// Describes a usage price for each dimension.
    /// </summary>
    [JsonPropertyName("rateCard")]
    public required IReadOnlyList<DimensionalPriceRate> RateCard
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PricingTerm? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RateCard.ValueEquals(other.RateCard)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RateCard);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
