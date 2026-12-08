using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of content in the block.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBedrockAgentcoreContentBlock>))]
public sealed class TypeBedrockAgentcoreContentBlock : OpenStringEnum<TypeBedrockAgentcoreContentBlock>
{
    private TypeBedrockAgentcoreContentBlock(string value) : base(value)
    {
    }

    public static readonly TypeBedrockAgentcoreContentBlock Text = new("text");

    public static readonly TypeBedrockAgentcoreContentBlock Image = new("image");

    public static readonly TypeBedrockAgentcoreContentBlock Resource = new("resource");

    public static readonly TypeBedrockAgentcoreContentBlock ResourceLink = new("resource_link");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onImage,
        Func<TResult> onResource,
        Func<TResult> onResourceLink,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Image => onImage(),
            _ when this == Resource => onResource(),
            _ when this == ResourceLink => onResourceLink(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onImage, Action onResource, Action onResourceLink, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Image) onImage();
        else if (this == Resource) onResource();
        else if (this == ResourceLink) onResourceLink();
        else otherwise(Value);
    }
}
