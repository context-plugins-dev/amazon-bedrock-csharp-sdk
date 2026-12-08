using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record RegistriesRecordsStatusRequest
{
    /// <summary>
    /// The target status for the registry record.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusRegistriesRecordsStatusRequest Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the status change, such as why the record was approved or rejected.
    /// </summary>
    [JsonPropertyName("statusReason")]
    public required string StatusReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
