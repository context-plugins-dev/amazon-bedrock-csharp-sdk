using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeVideoStandardGenerativeField>))]
public sealed class TypeVideoStandardGenerativeField : OpenStringEnum<TypeVideoStandardGenerativeField>
{
    private TypeVideoStandardGenerativeField(string value) : base(value)
    {
    }

    public static readonly TypeVideoStandardGenerativeField VideoSummary = new("VIDEO_SUMMARY");

    public static readonly TypeVideoStandardGenerativeField Iab = new("IAB");

    public static readonly TypeVideoStandardGenerativeField ChapterSummary = new("CHAPTER_SUMMARY");

    public TResult Match<TResult>(Func<TResult> onVideoSummary,
        Func<TResult> onIab,
        Func<TResult> onChapterSummary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VideoSummary => onVideoSummary(),
            _ when this == Iab => onIab(),
            _ when this == ChapterSummary => onChapterSummary(),
            _ => otherwise(Value)
        };

    public void Match(Action onVideoSummary, Action onIab, Action onChapterSummary, Action<string> otherwise)
    {
        if (this == VideoSummary) onVideoSummary();
        else if (this == Iab) onIab();
        else if (this == ChapterSummary) onChapterSummary();
        else otherwise(Value);
    }
}
