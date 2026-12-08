using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the inference profile. ACTIVE means that the inference profile is ready to be used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockInferenceProfilesApi>))]
public sealed class StatusAmazonBedrockInferenceProfilesApi : OpenStringEnum<StatusAmazonBedrockInferenceProfilesApi>
{
    private StatusAmazonBedrockInferenceProfilesApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockInferenceProfilesApi Active = new("ACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else otherwise(Value);
    }
}
