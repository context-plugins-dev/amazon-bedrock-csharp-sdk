using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of the inference profile. The following types are possible: SYSTEM_DEFINED – The inference profile is defined by Amazon Bedrock. You can route inference requests across regions with these inference profiles. APPLICATION – The inference profile was created by a user. This type of inference profile can track metrics and costs when invoking the model in it. The inference profile may route requests to one or multiple regions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockInferenceProfilesApi>))]
public sealed class TypeAmazonBedrockInferenceProfilesApi : OpenStringEnum<TypeAmazonBedrockInferenceProfilesApi>
{
    private TypeAmazonBedrockInferenceProfilesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockInferenceProfilesApi SystemDefined = new("SYSTEM_DEFINED");

    public static readonly TypeAmazonBedrockInferenceProfilesApi Application = new("APPLICATION");

    public TResult Match<TResult>(Func<TResult> onSystemDefined,
        Func<TResult> onApplication,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SystemDefined => onSystemDefined(),
            _ when this == Application => onApplication(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystemDefined, Action onApplication, Action<string> otherwise)
    {
        if (this == SystemDefined) onSystemDefined();
        else if (this == Application) onApplication();
        else otherwise(Value);
    }
}
