using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockDataAutomationProjectsApi>))]
public sealed class TypeAmazonBedrockDataAutomationProjectsApi : OpenStringEnum<TypeAmazonBedrockDataAutomationProjectsApi>
{
    private TypeAmazonBedrockDataAutomationProjectsApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockDataAutomationProjectsApi AudioContentModeration = new(
        "AUDIO_CONTENT_MODERATION");

    public static readonly TypeAmazonBedrockDataAutomationProjectsApi Transcript = new("TRANSCRIPT");

    public static readonly TypeAmazonBedrockDataAutomationProjectsApi TopicContentModeration = new(
        "TOPIC_CONTENT_MODERATION");

    public TResult Match<TResult>(Func<TResult> onAudioContentModeration,
        Func<TResult> onTranscript,
        Func<TResult> onTopicContentModeration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AudioContentModeration => onAudioContentModeration(),
            _ when this == Transcript => onTranscript(),
            _ when this == TopicContentModeration => onTopicContentModeration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAudioContentModeration,
        Action onTranscript,
        Action onTopicContentModeration,
        Action<string> otherwise)
    {
        if (this == AudioContentModeration) onAudioContentModeration();
        else if (this == Transcript) onTranscript();
        else if (this == TopicContentModeration) onTopicContentModeration();
        else otherwise(Value);
    }
}
