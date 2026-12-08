using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of browser enterprise policy. Available values are MANAGED and RECOMMENDED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockBrowsersApi>))]
public sealed class TypeAmazonBedrockBrowsersApi : OpenStringEnum<TypeAmazonBedrockBrowsersApi>
{
    private TypeAmazonBedrockBrowsersApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockBrowsersApi Managed = new("MANAGED");

    public static readonly TypeAmazonBedrockBrowsersApi Recommended = new("RECOMMENDED");

    public TResult Match<TResult>(Func<TResult> onManaged,
        Func<TResult> onRecommended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Managed => onManaged(),
            _ when this == Recommended => onRecommended(),
            _ => otherwise(Value)
        };

    public void Match(Action onManaged, Action onRecommended, Action<string> otherwise)
    {
        if (this == Managed) onManaged();
        else if (this == Recommended) onRecommended();
        else otherwise(Value);
    }
}
