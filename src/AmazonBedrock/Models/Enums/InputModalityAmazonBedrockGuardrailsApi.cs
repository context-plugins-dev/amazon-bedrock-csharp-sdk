using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InputModalityAmazonBedrockGuardrailsApi>))]
public sealed class InputModalityAmazonBedrockGuardrailsApi : OpenStringEnum<InputModalityAmazonBedrockGuardrailsApi>
{
    private InputModalityAmazonBedrockGuardrailsApi(string value) : base(value)
    {
    }

    public static readonly InputModalityAmazonBedrockGuardrailsApi Text = new("TEXT");

    public static readonly InputModalityAmazonBedrockGuardrailsApi Image = new("IMAGE");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onImage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Image => onImage(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onImage, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Image) onImage();
        else otherwise(Value);
    }
}
