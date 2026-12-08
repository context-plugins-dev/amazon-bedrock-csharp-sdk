using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<View>))]
public sealed class View : OpenStringEnum<View>
{
    private View(string value) : base(value)
    {
    }

    public static readonly View Full = new("full");

    public static readonly View WithoutDecryption = new("without_decryption");

    public TResult Match<TResult>(Func<TResult> onFull,
        Func<TResult> onWithoutDecryption,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Full => onFull(),
            _ when this == WithoutDecryption => onWithoutDecryption(),
            _ => otherwise(Value)
        };

    public void Match(Action onFull, Action onWithoutDecryption, Action<string> otherwise)
    {
        if (this == Full) onFull();
        else if (this == WithoutDecryption) onWithoutDecryption();
        else otherwise(Value);
    }
}
