using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAudioStandardGenerativeField>))]
public sealed class TypeAudioStandardGenerativeField : OpenStringEnum<TypeAudioStandardGenerativeField>
{
    private TypeAudioStandardGenerativeField(string value) : base(value)
    {
    }

    public static readonly TypeAudioStandardGenerativeField AudioSummary = new("AUDIO_SUMMARY");

    public static readonly TypeAudioStandardGenerativeField Iab = new("IAB");

    public static readonly TypeAudioStandardGenerativeField TopicSummary = new("TOPIC_SUMMARY");

    public TResult Match<TResult>(Func<TResult> onAudioSummary,
        Func<TResult> onIab,
        Func<TResult> onTopicSummary,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AudioSummary => onAudioSummary(),
            _ when this == Iab => onIab(),
            _ when this == TopicSummary => onTopicSummary(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudioSummary, Action onIab, Action onTopicSummary, Action<string> otherwise)
    {
        if (this == AudioSummary) onAudioSummary();
        else if (this == Iab) onIab();
        else if (this == TopicSummary) onTopicSummary();
        else otherwise(Value);
    }
}
