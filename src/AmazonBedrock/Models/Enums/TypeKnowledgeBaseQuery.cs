using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of query being performed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeKnowledgeBaseQuery>))]
public sealed class TypeKnowledgeBaseQuery : OpenStringEnum<TypeKnowledgeBaseQuery>
{
    private TypeKnowledgeBaseQuery(string value) : base(value)
    {
    }

    public static readonly TypeKnowledgeBaseQuery Text = new("TEXT");

    public static readonly TypeKnowledgeBaseQuery Image = new("IMAGE");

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
