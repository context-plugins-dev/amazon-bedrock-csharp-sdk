using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record ConverseResponse
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonPropertyName("output")]
    public required ConverseOutput Output
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason why the model stopped generating output.
    /// </summary>
    [JsonPropertyName("stopReason")]
    public required StopReason StopReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("usage")]
    public required TokenUsage Usage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("metrics")]
    public required ConverseMetrics Metrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional fields in the response that are unique to the model.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelResponseFields")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalModelResponseFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trace")]
    public ConverseTrace? Trace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceConfig")]
    public BedrockRuntimePerformanceConfiguration? PerformanceConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceTier")]
    public ServiceTier? ServiceTier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConverseResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Output.ValueEquals(other.Output)
            && StopReason.ValueEquals(other.StopReason)
            && Usage.ValueEquals(other.Usage)
            && Metrics.ValueEquals(other.Metrics)
            && AdditionalModelResponseFields.ValueEquals(other.AdditionalModelResponseFields)
            && Trace.ValueEquals(other.Trace)
            && PerformanceConfig.ValueEquals(other.PerformanceConfig)
            && ServiceTier.ValueEquals(other.ServiceTier)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Output);
        hash.AddValue(StopReason);
        hash.AddValue(Usage);
        hash.AddValue(Metrics);
        hash.AddValue(AdditionalModelResponseFields);
        hash.AddValue(Trace);
        hash.AddValue(PerformanceConfig);
        hash.AddValue(ServiceTier);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
