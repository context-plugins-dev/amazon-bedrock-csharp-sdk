using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// To return the action group invocation results directly in the InvokeInlineAgent response, specify RETURN_CONTROL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomControlAmazonBedrockAgentsApi>))]
public sealed class CustomControlAmazonBedrockAgentsApi : OpenStringEnum<CustomControlAmazonBedrockAgentsApi>
{
    private CustomControlAmazonBedrockAgentsApi(string value) : base(value)
    {
    }

    public static readonly CustomControlAmazonBedrockAgentsApi ReturnControl = new("RETURN_CONTROL");

    public TResult Match<TResult>(Func<TResult> onReturnControl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ReturnControl => onReturnControl(),
            _ => otherwise(Value)
        };

    public void Match(Action onReturnControl, Action<string> otherwise)
    {
        if (this == ReturnControl) onReturnControl();
        else otherwise(Value);
    }
}
