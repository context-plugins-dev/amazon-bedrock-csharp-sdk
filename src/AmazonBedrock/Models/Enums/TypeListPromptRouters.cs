using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListPromptRouters>))]
public sealed class TypeListPromptRouters : OpenStringEnum<TypeListPromptRouters>
{
    private TypeListPromptRouters(string value) : base(value)
    {
    }

    public static readonly TypeListPromptRouters Custom = new("custom");

    public static readonly TypeListPromptRouters Default = new("default");

    public TResult Match<TResult>(Func<TResult> onCustom, Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Custom => onCustom(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onCustom, Action onDefault, Action<string> otherwise)
    {
        if (this == Custom) onCustom();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
