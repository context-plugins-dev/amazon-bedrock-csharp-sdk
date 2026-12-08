using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of prompt template.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TemplateType>))]
public sealed class TemplateType : OpenStringEnum<TemplateType>
{
    private TemplateType(string value) : base(value)
    {
    }

    public static readonly TemplateType Text = new("TEXT");

    public static readonly TemplateType Chat = new("CHAT");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onChat, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Chat => onChat(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onChat, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Chat) onChat();
        else otherwise(Value);
    }
}
