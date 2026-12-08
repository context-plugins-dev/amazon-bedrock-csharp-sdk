using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeListBrowsers>))]
public sealed class TypeListBrowsers : OpenStringEnum<TypeListBrowsers>
{
    private TypeListBrowsers(string value) : base(value)
    {
    }

    public static readonly TypeListBrowsers System = new("SYSTEM");

    public static readonly TypeListBrowsers Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onSystem, Func<TResult> onCustom, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == System => onSystem(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystem, Action onCustom, Action<string> otherwise)
    {
        if (this == System) onSystem();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
