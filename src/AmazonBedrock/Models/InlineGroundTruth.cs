using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InlineGroundTruth
{
    /// <summary>
    /// Assertions for evaluation, reuses common model EvaluationContentList.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assertions")]
    public IReadOnlyList<EvaluationContent>? Assertions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedTrajectory")]
    public EvaluationExpectedTrajectory? ExpectedTrajectory { get; init; }

    /// <summary>
    /// A list of per-turn ground truth data, each containing an input prompt and expected response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("turns")]
    public IReadOnlyList<GroundTruthTurn>? Turns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InlineGroundTruth? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Assertions.ValueEquals(other.Assertions)
            && ExpectedTrajectory.ValueEquals(other.ExpectedTrajectory)
            && Turns.ValueEquals(other.Turns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Assertions);
        hash.AddValue(ExpectedTrajectory);
        hash.AddValue(Turns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
