using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record MessageStopEvent
{
    /// <summary>
    /// The reason why the model stopped generating output.
    /// </summary>
    [JsonPropertyName("stopReason")]
    public required StopReason StopReason
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The additional model response fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additionalModelResponseFields")]
    public IReadOnlyDictionary<string, JsonElement>? AdditionalModelResponseFields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MessageStopEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StopReason.ValueEquals(other.StopReason)
            && AdditionalModelResponseFields.ValueEquals(other.AdditionalModelResponseFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StopReason);
        hash.AddValue(AdditionalModelResponseFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
