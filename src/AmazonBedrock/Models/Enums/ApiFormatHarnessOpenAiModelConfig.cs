using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The API format to use when calling the OpenAI provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApiFormatHarnessOpenAiModelConfig>))]
public sealed class ApiFormatHarnessOpenAiModelConfig : OpenStringEnum<ApiFormatHarnessOpenAiModelConfig>
{
    private ApiFormatHarnessOpenAiModelConfig(string value) : base(value)
    {
    }

    public static readonly ApiFormatHarnessOpenAiModelConfig ChatCompletions = new("chat_completions");

    public static readonly ApiFormatHarnessOpenAiModelConfig Responses = new("responses");

    public TResult Match<TResult>(Func<TResult> onChatCompletions,
        Func<TResult> onResponses,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ChatCompletions => onChatCompletions(),
            _ when this == Responses => onResponses(),
            _ => otherwise(Value)
        };

    public void Match(Action onChatCompletions, Action onResponses, Action<string> otherwise)
    {
        if (this == ChatCompletions) onChatCompletions();
        else if (this == Responses) onResponses();
        else otherwise(Value);
    }
}
