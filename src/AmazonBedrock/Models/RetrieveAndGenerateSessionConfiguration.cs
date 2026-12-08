using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record RetrieveAndGenerateSessionConfiguration
{
    /// <summary>
    /// The ARN of the KMS key encrypting the session.
    /// </summary>
    [JsonPropertyName("kmsKeyArn")]
    public required string KmsKeyArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
