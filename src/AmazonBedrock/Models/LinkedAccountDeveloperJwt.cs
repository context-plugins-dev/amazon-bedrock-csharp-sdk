using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LinkedAccountDeveloperJwt
{
    /// <summary>
    /// The key ID (kid) from the JWT header. Identifies which key was used to sign the JWT.
    /// </summary>
    [JsonPropertyName("kid")]
    public required string Kid
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subject (sub) claim from the JWT payload. Identifies the principal that is the subject of the JWT.
    /// </summary>
    [JsonPropertyName("sub")]
    public required string Sub
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
