using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record SubmitRegistryRecordForApprovalResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the registry that contains the record.
    /// </summary>
    [JsonPropertyName("registryArn")]
    public required string RegistryArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the registry record.
    /// </summary>
    [JsonPropertyName("recordArn")]
    public required string RecordArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the registry record.
    /// </summary>
    [JsonPropertyName("recordId")]
    public required string RecordId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resulting status of the registry record after submission.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusSubmitRegistryRecordForApprovalResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the record was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
