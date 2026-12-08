using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record LinkedAccountSms
{
    /// <summary>
    /// The phone number in E.164 format (e.g., +1234567890).
    /// </summary>
    [JsonPropertyName("phoneNumber")]
    public required string PhoneNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
