using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record BedrockAgentcoreControlMetadataConfiguration
{
    /// <summary>
    /// A list of HTTP headers that are allowed to be propagated from incoming client requests to the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedRequestHeaders")]
    public IReadOnlyList<string>? AllowedRequestHeaders { get; init; }

    /// <summary>
    /// A list of URL query parameters that are allowed to be propagated from incoming gateway URL to the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedQueryParameters")]
    public IReadOnlyList<string>? AllowedQueryParameters { get; init; }

    /// <summary>
    /// A list of HTTP headers that are allowed to be propagated from the target response back to the client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedResponseHeaders")]
    public IReadOnlyList<string>? AllowedResponseHeaders { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BedrockAgentcoreControlMetadataConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedRequestHeaders.ValueEquals(other.AllowedRequestHeaders)
            && AllowedQueryParameters.ValueEquals(other.AllowedQueryParameters)
            && AllowedResponseHeaders.ValueEquals(other.AllowedResponseHeaders)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedRequestHeaders);
        hash.AddValue(AllowedQueryParameters);
        hash.AddValue(AllowedResponseHeaders);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
