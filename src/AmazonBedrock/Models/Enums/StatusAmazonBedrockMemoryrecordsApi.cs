using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the memory record operation (e.g., SUCCEEDED, FAILED).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockMemoryrecordsApi>))]
public sealed class StatusAmazonBedrockMemoryrecordsApi : OpenStringEnum<StatusAmazonBedrockMemoryrecordsApi>
{
    private StatusAmazonBedrockMemoryrecordsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockMemoryrecordsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAmazonBedrockMemoryrecordsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onSucceeded, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
