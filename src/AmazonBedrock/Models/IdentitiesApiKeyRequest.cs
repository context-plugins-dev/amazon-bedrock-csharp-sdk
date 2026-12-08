using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record IdentitiesApiKeyRequest
{
    /// <summary>
    /// The identity token of the workload from which you want to retrieve the API key.
    /// </summary>
    [JsonPropertyName("workloadIdentityToken")]
    public required string WorkloadIdentityToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The credential provider name for the resource from which you are retrieving the API key.
    /// </summary>
    [JsonPropertyName("resourceCredentialProviderName")]
    public required string ResourceCredentialProviderName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
