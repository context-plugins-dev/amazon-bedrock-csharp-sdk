using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record MppPaymentInput
{
    /// <summary>
    /// The MPP protocol version, for example "1" or "2".
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The raw WWW-Authenticate: Payment header value from the 402 response, passed verbatim. Provide exactly one entry. The service uses this value to generate the payment credential.
    /// </summary>
    [JsonPropertyName("wwwAuthenticateHeaders")]
    public required IReadOnlyList<string> WwwAuthenticateHeaders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Authorizes the service to sign a payment whose blockchain network (gas) fees are charged to your wallet, on top of the payment amount. The challenge indicates who sponsors the network fees. When the challenge does not sponsor them, the service signs the payment only if this field is true. Otherwise it returns a validation error, so you can decide whether to pay the fees or obtain a challenge that sponsors them. Optional. When omitted or false, you decline to pay network fees. This field has no effect on challenges that already sponsor the fees.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buyerPaysGasFees")]
    public bool? BuyerPaysGasFees { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MppPaymentInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Version.ValueEquals(other.Version)
            && WwwAuthenticateHeaders.ValueEquals(other.WwwAuthenticateHeaders)
            && BuyerPaysGasFees.ValueEquals(other.BuyerPaysGasFees)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Version);
        hash.AddValue(WwwAuthenticateHeaders);
        hash.AddValue(BuyerPaysGasFees);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
