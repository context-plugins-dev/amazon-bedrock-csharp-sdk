using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record DomainOverride
{
    /// <summary>
    /// The default public domain name for the gateway. The gateway advertises this domain when a request doesn't select a specific domain.
    /// </summary>
    [JsonPropertyName("defaultDomain")]
    public required string DefaultDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional public domain names for the gateway, up to 10. Don't repeat the default domain or list a domain more than once. A request can select one of these domains, or the default domain, with the x-amzn-bedrock-agentcore-gateway-domain header. The gateway rejects a request that selects a domain that isn't configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("alternateDomains")]
    public IReadOnlyList<string>? AlternateDomains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainOverride? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultDomain.ValueEquals(other.DefaultDomain)
            && AlternateDomains.ValueEquals(other.AlternateDomains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultDomain);
        hash.AddValue(AlternateDomains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
