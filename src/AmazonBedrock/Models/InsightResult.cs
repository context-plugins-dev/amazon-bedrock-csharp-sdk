using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

public record InsightResult
{
    /// <summary>
    /// The type of insight. FAILURE indicates a group of related failures.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; } = "FAILURE";

    /// <summary>
    /// A generated label for the insight. The name is not an identifier and can differ between batch evaluations.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the failure pattern that the insight represents.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the insight was generated.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of distinct sessions affected by the insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("affectedSessionCount")]
    public int? AffectedSessionCount { get; init; }

    /// <summary>
    /// A sample of up to 10 sessions affected by the insight. Returned only when the insight has no root causes. Otherwise, sample sessions are returned for each root cause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sampleSessions")]
    public IReadOnlyList<SampleSession>? SampleSessions { get; init; }

    /// <summary>
    /// The root causes identified for the insight.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rootCauses")]
    public IReadOnlyList<InsightRootCause>? RootCauses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InsightResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AffectedSessionCount.ValueEquals(other.AffectedSessionCount)
            && SampleSessions.ValueEquals(other.SampleSessions)
            && RootCauses.ValueEquals(other.RootCauses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CreatedAt);
        hash.AddValue(AffectedSessionCount);
        hash.AddValue(SampleSessions);
        hash.AddValue(RootCauses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
