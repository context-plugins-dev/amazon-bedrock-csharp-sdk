using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The API format to use when calling the Bedrock provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApiFormat>))]
public sealed class ApiFormat : OpenStringEnum<ApiFormat>
{
    private ApiFormat(string value) : base(value)
    {
    }

    public static readonly ApiFormat ConverseStream = new("converse_stream");

    public static readonly ApiFormat Responses = new("responses");

    public static readonly ApiFormat ChatCompletions = new("chat_completions");

    public TResult Match<TResult>(Func<TResult> onConverseStream,
        Func<TResult> onResponses,
        Func<TResult> onChatCompletions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConverseStream => onConverseStream(),
            _ when this == Responses => onResponses(),
            _ when this == ChatCompletions => onChatCompletions(),
            _ => otherwise(Value)
        };

    public void Match(Action onConverseStream, Action onResponses, Action onChatCompletions, Action<string> otherwise)
    {
        if (this == ConverseStream) onConverseStream();
        else if (this == Responses) onResponses();
        else if (this == ChatCompletions) onChatCompletions();
        else otherwise(Value);
    }
}
