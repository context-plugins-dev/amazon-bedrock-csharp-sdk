using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Extensions;
using AmazonBedrock.Core.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Models;

public record AudioLanguageConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputLanguages")]
    public IReadOnlyList<InputLanguage>? InputLanguages { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generativeOutputLanguage")]
    public GenerativeOutputLanguage? GenerativeOutputLanguage { get; init; }

    /// <summary>
    /// Enable multiple language identification in audio
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identifyMultipleLanguages")]
    public bool? IdentifyMultipleLanguages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AudioLanguageConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputLanguages.ValueEquals(other.InputLanguages)
            && GenerativeOutputLanguage.ValueEquals(other.GenerativeOutputLanguage)
            && IdentifyMultipleLanguages.ValueEquals(other.IdentifyMultipleLanguages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputLanguages);
        hash.AddValue(GenerativeOutputLanguage);
        hash.AddValue(IdentifyMultipleLanguages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
