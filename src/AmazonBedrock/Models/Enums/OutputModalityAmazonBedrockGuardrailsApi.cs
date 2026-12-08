using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OutputModalityAmazonBedrockGuardrailsApi>))]
public sealed class OutputModalityAmazonBedrockGuardrailsApi : OpenStringEnum<OutputModalityAmazonBedrockGuardrailsApi>
{
    private OutputModalityAmazonBedrockGuardrailsApi(string value) : base(value)
    {
    }

    public static readonly OutputModalityAmazonBedrockGuardrailsApi Text = new("TEXT");

    public static readonly OutputModalityAmazonBedrockGuardrailsApi Image = new("IMAGE");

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
