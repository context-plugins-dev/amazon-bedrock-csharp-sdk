using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record EvaluationReferenceInput
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("context")]
    public required Context Context
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedResponse")]
    public EvaluationContent? ExpectedResponse { get; init; }

    /// <summary>
    /// A list of assertion statements for session-level evaluation. Each assertion describes an expected behavior or outcome the agent should demonstrate during the session.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assertions")]
    public IReadOnlyList<EvaluationContent>? Assertions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expectedTrajectory")]
    public EvaluationExpectedTrajectory? ExpectedTrajectory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationReferenceInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Context.ValueEquals(other.Context)
            && ExpectedResponse.ValueEquals(other.ExpectedResponse)
            && Assertions.ValueEquals(other.Assertions)
            && ExpectedTrajectory.ValueEquals(other.ExpectedTrajectory)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Context);
        hash.AddValue(ExpectedResponse);
        hash.AddValue(Assertions);
        hash.AddValue(ExpectedTrajectory);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
