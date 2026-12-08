using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ValidateFlowDefinitionResponse
{
    /// <summary>
    /// Contains an array of objects, each of which contains an error identified by validation.
    /// </summary>
    [JsonPropertyName("validations")]
    public required IReadOnlyList<FlowValidation> Validations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ValidateFlowDefinitionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Validations.ValueEquals(other.Validations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Validations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
