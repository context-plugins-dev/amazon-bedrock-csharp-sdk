using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record ExternalProxy
{
    /// <summary>
    /// The hostname of the proxy server. Must be a valid DNS hostname (maximum 253 characters).
    /// </summary>
    [JsonPropertyName("server")]
    public required string Server
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port number of the proxy server. Valid range: 1-65535.
    /// </summary>
    [JsonPropertyName("port")]
    public required int Port { get; init; }

    /// <summary>
    /// Optional array of domain patterns that should route through this specific proxy. Supports .example.com for subdomain matching (matches any subdomain of example.com) or example.com for exact domain matching. If omitted, this proxy acts as a catch-all for domains not matched by other proxies. Maximum 100 patterns per proxy, each up to 253 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domainPatterns")]
    public IReadOnlyList<string>? DomainPatterns { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentials")]
    public ProxyCredentials? Credentials { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalProxy? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Server.ValueEquals(other.Server)
            && Port.ValueEquals(other.Port)
            && DomainPatterns.ValueEquals(other.DomainPatterns)
            && Credentials.ValueEquals(other.Credentials)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Server);
        hash.AddValue(Port);
        hash.AddValue(DomainPatterns);
        hash.AddValue(Credentials);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
