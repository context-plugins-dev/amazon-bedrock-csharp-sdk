using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetDatasetResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the dataset.
    /// </summary>
    [JsonPropertyName("datasetArn")]
    public required string DatasetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the dataset.
    /// </summary>
    [JsonPropertyName("datasetId")]
    public required string DatasetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resolved version: "DRAFT" (default) or the requested version number.
    /// </summary>
    [JsonPropertyName("datasetVersion")]
    public required string DatasetVersion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the dataset.
    /// </summary>
    [JsonPropertyName("datasetName")]
    public required string DatasetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description of the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The current status of the dataset.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusVariantMfzfgp Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Publish synchronization state. Only authoritative when status is ACTIVE. MODIFIED indicates DRAFT has unpublished changes. UNMODIFIED indicates DRAFT matches the latest published version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draftStatus")]
    public DraftStatusGetDatasetResponse? DraftStatus { get; init; }

    /// <summary>
    /// Populated when status is CREATE_FAILED, UPDATE_FAILED, or DELETE_FAILED. Describes the reason for the failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failureReason")]
    public string? FailureReason { get; init; }

    /// <summary>
    /// The schema type declared at create time. Immutable after creation.
    /// </summary>
    [JsonPropertyName("schemaType")]
    public required SchemaTypeGetDatasetResponse SchemaType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// KMS key ARN used for server-side encryption on service Amazon S3 writes, if configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsKeyArn")]
    public string? KmsKeyArn { get; init; }

    /// <summary>
    /// The number of examples in the DRAFT.
    /// </summary>
    [JsonPropertyName("exampleCount")]
    public required int ExampleCount { get; init; }

    /// <summary>
    /// Presigned Amazon S3 URL to download the consolidated dataset file for the resolved version. Expires after 5 minutes. Omitted if the file does not yet exist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downloadUrl")]
    public string? DownloadUrl { get; init; }

    /// <summary>
    /// Expiry timestamp for the download URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downloadUrlExpiresAt")]
    public string? DownloadUrlExpiresAt { get; init; }

    /// <summary>
    /// The timestamp when the dataset was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the dataset was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required string UpdatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The tags associated with the dataset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDatasetResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DatasetArn.ValueEquals(other.DatasetArn)
            && DatasetId.ValueEquals(other.DatasetId)
            && DatasetVersion.ValueEquals(other.DatasetVersion)
            && DatasetName.ValueEquals(other.DatasetName)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && DraftStatus.ValueEquals(other.DraftStatus)
            && FailureReason.ValueEquals(other.FailureReason)
            && SchemaType.ValueEquals(other.SchemaType)
            && KmsKeyArn.ValueEquals(other.KmsKeyArn)
            && ExampleCount.ValueEquals(other.ExampleCount)
            && DownloadUrl.ValueEquals(other.DownloadUrl)
            && DownloadUrlExpiresAt.ValueEquals(other.DownloadUrlExpiresAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DatasetArn);
        hash.AddValue(DatasetId);
        hash.AddValue(DatasetVersion);
        hash.AddValue(DatasetName);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(DraftStatus);
        hash.AddValue(FailureReason);
        hash.AddValue(SchemaType);
        hash.AddValue(KmsKeyArn);
        hash.AddValue(ExampleCount);
        hash.AddValue(DownloadUrl);
        hash.AddValue(DownloadUrlExpiresAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
