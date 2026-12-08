using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The input type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockAgentsApi>))]
public sealed class TypeAmazonBedrockAgentsApi : OpenStringEnum<TypeAmazonBedrockAgentsApi>
{
    private TypeAmazonBedrockAgentsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockAgentsApi Text = new("TEXT");

    public static readonly TypeAmazonBedrockAgentsApi ReturnControl = new("RETURN_CONTROL");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onReturnControl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == ReturnControl => onReturnControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onReturnControl, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == ReturnControl) onReturnControl();
        else otherwise(Value);
    }
}
