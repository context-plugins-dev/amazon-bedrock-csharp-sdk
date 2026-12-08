using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<GenerativeOutputLanguage>))]
public sealed class GenerativeOutputLanguage : OpenStringEnum<GenerativeOutputLanguage>
{
    private GenerativeOutputLanguage(string value) : base(value)
    {
    }

    public static readonly GenerativeOutputLanguage Default = new("DEFAULT");

    public static readonly GenerativeOutputLanguage En = new("EN");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onEn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == En => onEn(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onEn, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == En) onEn();
        else otherwise(Value);
    }
}
