using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record OnBehalfOfAuthenticationConfig
{
    /// <summary>
    /// The client authentication method to use during the on-behalf-of token exchange. The NO_CLIENT option omits the clientId and clientSecret during the on-behalf-of token exchange with the identity provider.
    /// </summary>
    [JsonPropertyName("clientAuthenticationMethod")]
    public string ClientAuthenticationMethod { get; } = "NO_CLIENT";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
