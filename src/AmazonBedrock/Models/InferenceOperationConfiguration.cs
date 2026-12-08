using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InferenceOperationConfiguration
{
    /// <summary>
    /// The request path for this operation (for example, /v1/messages or /v1/responses).
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provider path to forward requests to, if it differs from the request path. For example, /anthropic/v1/messages when the provider expects a different path than the client-facing /v1/messages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerPath")]
    public string? ProviderPath { get; init; }

    /// <summary>
    /// The list of models supported for this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("models")]
    public IReadOnlyList<ModelEntry>? Models { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InferenceOperationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Path.ValueEquals(other.Path)
            && ProviderPath.ValueEquals(other.ProviderPath)
            && Models.ValueEquals(other.Models)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Path);
        hash.AddValue(ProviderPath);
        hash.AddValue(Models);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
