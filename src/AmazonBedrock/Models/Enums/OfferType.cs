using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OfferType>))]
public sealed class OfferType : OpenStringEnum<OfferType>
{
    private OfferType(string value) : base(value)
    {
    }

    public static readonly OfferType All = new("ALL");

    public static readonly OfferType Public = new("PUBLIC");

    public TResult Match<TResult>(Func<TResult> onAll, Func<TResult> onPublic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Public => onPublic(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onPublic, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Public) onPublic();
        else otherwise(Value);
    }
}
