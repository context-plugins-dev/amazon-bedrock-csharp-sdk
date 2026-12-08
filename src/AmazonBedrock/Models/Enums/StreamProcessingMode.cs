using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The processing mode. The processing mode. For more information, see Configure streaming response behavior in the Amazon Bedrock User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StreamProcessingMode>))]
public sealed class StreamProcessingMode : OpenStringEnum<StreamProcessingMode>
{
    private StreamProcessingMode(string value) : base(value)
    {
    }

    public static readonly StreamProcessingMode Sync = new("sync");

    public static readonly StreamProcessingMode Async = new("async");

    public TResult Match<TResult>(Func<TResult> onSync, Func<TResult> onAsync, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sync => onSync(),
            _ when this == Async => onAsync(),
            _ => otherwise(Value)
        };

    public void Match(Action onSync, Action onAsync, Action<string> otherwise)
    {
        if (this == Sync) onSync();
        else if (this == Async) onAsync();
        else otherwise(Value);
    }
}
