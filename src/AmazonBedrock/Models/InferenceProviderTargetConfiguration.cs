using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InferenceProviderTargetConfiguration
{
    /// <summary>
    /// The HTTPS endpoint of the inference provider that the gateway forwards requests to.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("modelMapping")]
    public ModelMapping? ModelMapping { get; init; }

    /// <summary>
    /// A list of per-operation configurations that map request paths to the models supported for each operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operations")]
    public IReadOnlyList<InferenceOperationConfiguration>? Operations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InferenceProviderTargetConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Endpoint.ValueEquals(other.Endpoint)
            && ModelMapping.ValueEquals(other.ModelMapping)
            && Operations.ValueEquals(other.Operations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Endpoint);
        hash.AddValue(ModelMapping);
        hash.AddValue(Operations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
