using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The behavior when the Lambda function times out, returns an error, or returns an invalid response. The default is DENY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureModeAmazonBedrockHarnessesApi>))]
public sealed class FailureModeAmazonBedrockHarnessesApi : OpenStringEnum<FailureModeAmazonBedrockHarnessesApi>
{
    private FailureModeAmazonBedrockHarnessesApi(string value) : base(value)
    {
    }

    public static readonly FailureModeAmazonBedrockHarnessesApi Allow = new("allow");

    public static readonly FailureModeAmazonBedrockHarnessesApi Deny = new("deny");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onDeny, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
