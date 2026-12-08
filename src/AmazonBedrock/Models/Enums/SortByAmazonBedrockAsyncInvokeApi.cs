using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SortByAmazonBedrockAsyncInvokeApi>))]
public sealed class SortByAmazonBedrockAsyncInvokeApi : OpenStringEnum<SortByAmazonBedrockAsyncInvokeApi>
{
    private SortByAmazonBedrockAsyncInvokeApi(string value) : base(value)
    {
    }

    public static readonly SortByAmazonBedrockAsyncInvokeApi SubmissionTime = new("SubmissionTime");

    public TResult Match<TResult>(Func<TResult> onSubmissionTime, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SubmissionTime => onSubmissionTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmissionTime, Action<string> otherwise)
    {
        if (this == SubmissionTime) onSubmissionTime();
        else otherwise(Value);
    }
}
