using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record GetRetrievalInstructionResponse
{
    /// <summary>
    /// The identifier of the retrieval instruction.
    /// </summary>
    [JsonPropertyName("retrievalInstructionId")]
    public required string RetrievalInstructionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the retrieval instruction.
    /// </summary>
    [JsonPropertyName("retrievalInstructionArn")]
    public required string RetrievalInstructionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the retrieval instruction.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether you can use the instruction. You can resolve only an ACTIVE instruction at retrieval time. Monotone: INACTIVE to ACTIVE once, never back. Numbered versions are always ACTIVE.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusGetRetrievalInstructionResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The outcome or in-progress state of the most recent create or update. CREATING or UPDATING means the operation is still running. Independent of status. Always has a value from the create 202 onward. On a numbered version this is always CREATE_SUCCESSFUL: a version is created once, from reviewed content, and is immutable.
    /// </summary>
    [JsonPropertyName("lastTransitionStatus")]
    public required LastTransitionStatusGetRetrievalInstructionResponse LastTransitionStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instruction")]
    public RetrievalInstructionContent? Instruction { get; init; }

    /// <summary>
    /// When the retrieval instruction was created. On a numbered version, when that version was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// When the retrieval instruction was last updated. Equal to createdAt on a numbered version, which is immutable.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// A description of the retrieval instruction. On a numbered version, the description of that version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN of the customer managed KMS key protecting this content, when one was supplied at create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customerEncryptionKeyArn")]
    public string? CustomerEncryptionKeyArn { get; init; }

    /// <summary>
    /// Why the most recent create or update was rejected. One entry for each rejected field, or a single entry when the review itself failed. Each entry has a machine-readable code and a message, and names the field when it applies to one. The service includes this field only when lastTransitionStatus is CREATE_FAILED or UPDATE_FAILED. Never present on a numbered version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionStatusReasons")]
    public IReadOnlyList<RetrievalInstructionFailureReason>? LastTransitionStatusReasons { get; init; }

    /// <summary>
    /// The version this response describes: a version number, or DRAFT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    /// <summary>
    /// The largest version number that currently exists for this retrieval instruction, that is, the newest version you can retrieve. Present only on a DRAFT read, and only when at least one version exists. Because version numbers are never reused, deleting versions can leave gaps: this is the newest existing version, not a count and not the highest number ever created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestVersion")]
    public string? LatestVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRetrievalInstructionResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RetrievalInstructionId.ValueEquals(other.RetrievalInstructionId)
            && RetrievalInstructionArn.ValueEquals(other.RetrievalInstructionArn)
            && Name.ValueEquals(other.Name)
            && Status.ValueEquals(other.Status)
            && LastTransitionStatus.ValueEquals(other.LastTransitionStatus)
            && Instruction.ValueEquals(other.Instruction)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Description.ValueEquals(other.Description)
            && CustomerEncryptionKeyArn.ValueEquals(other.CustomerEncryptionKeyArn)
            && LastTransitionStatusReasons.ValueEquals(other.LastTransitionStatusReasons)
            && Version.ValueEquals(other.Version)
            && LatestVersion.ValueEquals(other.LatestVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RetrievalInstructionId);
        hash.AddValue(RetrievalInstructionArn);
        hash.AddValue(Name);
        hash.AddValue(Status);
        hash.AddValue(LastTransitionStatus);
        hash.AddValue(Instruction);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Description);
        hash.AddValue(CustomerEncryptionKeyArn);
        hash.AddValue(LastTransitionStatusReasons);
        hash.AddValue(Version);
        hash.AddValue(LatestVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
