using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SecretsManagerLocation
{
    /// <summary>
    /// The ARN of the Amazon Web Services Secrets Manager secret containing the certificate.
    /// </summary>
    [JsonPropertyName("secretArn")]
    public required string SecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
