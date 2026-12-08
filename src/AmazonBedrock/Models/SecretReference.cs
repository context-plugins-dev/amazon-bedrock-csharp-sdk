using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record SecretReference
{
    /// <summary>
    /// The ID of the Amazon Web Services Secrets Manager secret that stores the secret value.
    /// </summary>
    [JsonPropertyName("secretId")]
    public required string SecretId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The JSON key used to extract the secret value from the Amazon Web Services Secrets Manager secret.
    /// </summary>
    [JsonPropertyName("jsonKey")]
    public required string JsonKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
