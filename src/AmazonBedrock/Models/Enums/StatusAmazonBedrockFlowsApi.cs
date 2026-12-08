using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The status of the flow. When you submit this request, the status will be NotPrepared. If creation fails, the status becomes Failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonBedrockFlowsApi>))]
public sealed class StatusAmazonBedrockFlowsApi : OpenStringEnum<StatusAmazonBedrockFlowsApi>
{
    private StatusAmazonBedrockFlowsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonBedrockFlowsApi Failed = new("Failed");

    public static readonly StatusAmazonBedrockFlowsApi Prepared = new("Prepared");

    public static readonly StatusAmazonBedrockFlowsApi Preparing = new("Preparing");

    public static readonly StatusAmazonBedrockFlowsApi NotPrepared = new("NotPrepared");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onPrepared,
        Func<TResult> onPreparing,
        Func<TResult> onNotPrepared,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Prepared => onPrepared(),
            _ when this == Preparing => onPreparing(),
            _ when this == NotPrepared => onNotPrepared(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onPrepared,
        Action onPreparing,
        Action onNotPrepared,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Prepared) onPrepared();
        else if (this == Preparing) onPreparing();
        else if (this == NotPrepared) onNotPrepared();
        else otherwise(Value);
    }
}
