using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetProvisionedModelThroughputResponse
{
    /// <summary>
    /// The number of model units allocated to this Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("modelUnits")]
    public required int ModelUnits { get; init; }

    /// <summary>
    /// The number of model units that was requested for this Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("desiredModelUnits")]
    public required int DesiredModelUnits { get; init; }

    /// <summary>
    /// The name of the Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("provisionedModelName")]
    public required string ProvisionedModelName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("provisionedModelArn")]
    public required string ProvisionedModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the model associated with this Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("modelArn")]
    public required string ModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the model requested to be associated to this Provisioned Throughput. This value differs from the modelArn if updating hasn't completed.
    /// </summary>
    [JsonPropertyName("desiredModelArn")]
    public required string DesiredModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the base model for which the Provisioned Throughput was created, or of the base model that the custom model for which the Provisioned Throughput was created was customized.
    /// </summary>
    [JsonPropertyName("foundationModelArn")]
    public required string FoundationModelArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusAmazonBedrockProvisionedModelThroughputApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp of the creation time for this Provisioned Throughput.
    /// </summary>
    [JsonPropertyName("creationTime")]
    public required DateTimeOffset CreationTime { get; init; }

    /// <summary>
    /// The timestamp of the last time that this Provisioned Throughput was modified.
    /// </summary>
    [JsonPropertyName("lastModifiedTime")]
    public required DateTimeOffset LastModifiedTime { get; init; }

    /// <summary>
    /// A failure message for any issues that occurred during creation, updating, or deletion of the Provisioned Throughput.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureMessage")]
    public string? FailureMessage { get; init; }

    /// <summary>
    /// Commitment duration of the Provisioned Throughput.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitmentDuration")]
    public CommitmentDuration? CommitmentDuration { get; init; }

    /// <summary>
    /// The timestamp for when the commitment term for the Provisioned Throughput expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitmentExpirationTime")]
    public DateTimeOffset? CommitmentExpirationTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
