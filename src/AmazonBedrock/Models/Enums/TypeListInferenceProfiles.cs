using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListInferenceProfiles>))]
public sealed class TypeListInferenceProfiles : OpenStringEnum<TypeListInferenceProfiles>
{
    private TypeListInferenceProfiles(string value) : base(value)
    {
    }

    public static readonly TypeListInferenceProfiles SystemDefined = new("SYSTEM_DEFINED");

    public static readonly TypeListInferenceProfiles Application = new("APPLICATION");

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
