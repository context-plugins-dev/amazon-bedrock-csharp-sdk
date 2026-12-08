using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LinkedAccountEmail
{
    /// <summary>
    /// The email address used for the linked account. Must be a valid email format.
    /// </summary>
    [JsonPropertyName("emailAddress")]
    public required string EmailAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
