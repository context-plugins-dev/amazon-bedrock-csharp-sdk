using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data retention mode set for the account.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModePutAccountDataRetentionResponse>))]
public sealed class ModePutAccountDataRetentionResponse : OpenStringEnum<ModePutAccountDataRetentionResponse>
{
    private ModePutAccountDataRetentionResponse(string value) : base(value)
    {
    }

    public static readonly ModePutAccountDataRetentionResponse Default = new("default");

    public static readonly ModePutAccountDataRetentionResponse None = new("none");

    public static readonly ModePutAccountDataRetentionResponse AwsReview = new("aws_review");

    public static readonly ModePutAccountDataRetentionResponse ProviderDataShare = new("provider_data_share");

    public static readonly ModePutAccountDataRetentionResponse Inherit = new("inherit");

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
