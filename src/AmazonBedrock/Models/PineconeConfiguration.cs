using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record PineconeConfiguration
{
    /// <summary>
    /// The endpoint URL for your index management page.
    /// </summary>
    [JsonPropertyName("connectionString")]
    public required string ConnectionString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the secret that you created in Secrets Manager that is linked to your Pinecone API key.
    /// </summary>
    [JsonPropertyName("credentialsSecretArn")]
    public required string CredentialsSecretArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The namespace to be used to write new data to your database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonPropertyName("fieldMapping")]
    public required PineconeFieldMapping FieldMapping
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
