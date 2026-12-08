using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record PassthroughTargetConfiguration
{
    /// <summary>
    /// The HTTPS endpoint that the gateway forwards requests to for this passthrough target.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The application protocol that the passthrough target implements. This value is required for passthrough targets: MCP - The Model Context Protocol. A2A - The Agent-to-Agent protocol. INFERENCE - The protocol for routing requests to a large language model (LLM) provider. CUSTOM - A custom application protocol.
    /// </summary>
    [JsonPropertyName("protocolType")]
    public required ProtocolTypeAmazonBedrockOperationsApi ProtocolType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema")]
    public HttpApiSchemaConfiguration? Schema { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stickinessConfiguration")]
    public StickinessConfiguration? StickinessConfiguration { get; init; }

    /// <summary>
    /// A map of static query parameters that the gateway always appends to the outbound URL when forwarding requests to the target. The total outbound URL length, which includes the endpoint and the percent-encoded query parameters, is enforced by the service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("staticQueryParameters")]
    public IReadOnlyDictionary<string, string>? StaticQueryParameters
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Controls precedence when a client request supplies a query parameter whose name matches a configured static query parameter. If not set, defaults to CLIENT_OVERRIDE: CLIENT_OVERRIDE - The client-supplied value overrides the configured static value for that parameter name. STATIC_OVERRIDE - The configured static value is retained, overriding the client-supplied value for that parameter name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("staticQueryParameterConflictResolution")]
    public StaticQueryParameterConflictResolution? StaticQueryParameterConflictResolution { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PassthroughTargetConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Endpoint.ValueEquals(other.Endpoint)
            && ProtocolType.ValueEquals(other.ProtocolType)
            && Schema.ValueEquals(other.Schema)
            && StickinessConfiguration.ValueEquals(other.StickinessConfiguration)
            && StaticQueryParameters.ValueEquals(other.StaticQueryParameters)
            && StaticQueryParameterConflictResolution.ValueEquals(other.StaticQueryParameterConflictResolution)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Endpoint);
        hash.AddValue(ProtocolType);
        hash.AddValue(Schema);
        hash.AddValue(StickinessConfiguration);
        hash.AddValue(StaticQueryParameters);
        hash.AddValue(StaticQueryParameterConflictResolution);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
