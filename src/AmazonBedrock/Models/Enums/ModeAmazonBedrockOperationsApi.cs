using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data retention mode configured for the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModeAmazonBedrockOperationsApi>))]
public sealed class ModeAmazonBedrockOperationsApi : OpenStringEnum<ModeAmazonBedrockOperationsApi>
{
    private ModeAmazonBedrockOperationsApi(string value) : base(value)
    {
    }

    public static readonly ModeAmazonBedrockOperationsApi Default = new("default");

    public static readonly ModeAmazonBedrockOperationsApi None = new("none");

    public static readonly ModeAmazonBedrockOperationsApi AwsReview = new("aws_review");

    public static readonly ModeAmazonBedrockOperationsApi ProviderDataShare = new("provider_data_share");

    public static readonly ModeAmazonBedrockOperationsApi Inherit = new("inherit");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onNone,
        Func<TResult> onAwsReview,
        Func<TResult> onProviderDataShare,
        Func<TResult> onInherit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == None => onNone(),
            _ when this == AwsReview => onAwsReview(),
            _ when this == ProviderDataShare => onProviderDataShare(),
            _ when this == Inherit => onInherit(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault,
        Action onNone,
        Action onAwsReview,
        Action onProviderDataShare,
        Action onInherit,
        Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == None) onNone();
        else if (this == AwsReview) onAwsReview();
        else if (this == ProviderDataShare) onProviderDataShare();
        else if (this == Inherit) onInherit();
        else otherwise(Value);
    }
}
