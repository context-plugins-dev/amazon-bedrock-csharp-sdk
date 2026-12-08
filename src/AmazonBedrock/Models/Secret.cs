using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record Secret
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the secret in Amazon Web Services Secrets Manager.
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
