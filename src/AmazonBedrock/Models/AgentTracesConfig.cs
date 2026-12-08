using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;

namespace AmazonBedrock.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record AgentTracesConfig
{
    /// <summary>
    /// Agent traces provided as inline session spans in OpenTelemetry format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sessionSpans")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? SessionSpans
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloudwatchLogs")]
    public CloudWatchLogsTraceConfig? CloudwatchLogs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("batchEvaluation")]
    public BatchEvaluationTraceConfig? BatchEvaluation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onlineEvaluation")]
    public OnlineEvaluationTraceConfig? OnlineEvaluation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentTracesConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SessionSpans.ValueEquals(other.SessionSpans)
            && CloudwatchLogs.ValueEquals(other.CloudwatchLogs)
            && BatchEvaluation.ValueEquals(other.BatchEvaluation)
            && OnlineEvaluation.ValueEquals(other.OnlineEvaluation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SessionSpans);
        hash.AddValue(CloudwatchLogs);
        hash.AddValue(BatchEvaluation);
        hash.AddValue(OnlineEvaluation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
