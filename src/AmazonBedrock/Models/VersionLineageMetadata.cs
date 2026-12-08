using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record VersionLineageMetadata
{
    /// <summary>
    /// A list of parent version identifiers. Regular commits have 0-1 parents. Merge commits have 2 parents: the target branch parent and the source branch parent. The first parent represents the primary lineage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentVersionIds")]
    public IReadOnlyList<string>? ParentVersionIds { get; init; }

    /// <summary>
    /// The branch name for this version. If not specified, inherits the parent's branch or defaults to mainline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("branchName")]
    public string? BranchName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public VersionCreatedBySource? CreatedBy { get; init; }

    /// <summary>
    /// A commit message describing the changes in this version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commitMessage")]
    public string? CommitMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VersionLineageMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentVersionIds.ValueEquals(other.ParentVersionIds)
            && BranchName.ValueEquals(other.BranchName)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && CommitMessage.ValueEquals(other.CommitMessage)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentVersionIds);
        hash.AddValue(BranchName);
        hash.AddValue(CreatedBy);
        hash.AddValue(CommitMessage);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
