using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The enterprise policy type. See BrowserEnterprisePolicyType.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockSessionsApi>))]
public sealed class TypeAmazonBedrockSessionsApi : OpenStringEnum<TypeAmazonBedrockSessionsApi>
{
    private TypeAmazonBedrockSessionsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockSessionsApi Managed = new("MANAGED");

    public static readonly TypeAmazonBedrockSessionsApi Recommended = new("RECOMMENDED");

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
