using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The commitment duration requested for the Provisioned Throughput. Billing occurs hourly and is discounted for longer commitment terms. To request a no-commit Provisioned Throughput, omit this field. Custom models support all levels of commitment. To see which base models support no commitment, see Supported regions and models for Provisioned Throughput in the Amazon Bedrock User Guide
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CommitmentDurationProvisionedModelThroughputRequest>))]
public sealed class CommitmentDurationProvisionedModelThroughputRequest : OpenStringEnum<CommitmentDurationProvisionedModelThroughputRequest>
{
    private CommitmentDurationProvisionedModelThroughputRequest(string value) : base(value)
    {
    }

    public static readonly CommitmentDurationProvisionedModelThroughputRequest OneMonth = new("OneMonth");

    public static readonly CommitmentDurationProvisionedModelThroughputRequest SixMonths = new("SixMonths");

    public TResult Match<TResult>(Func<TResult> onOneMonth,
        Func<TResult> onSixMonths,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneMonth => onOneMonth(),
            _ when this == SixMonths => onSixMonths(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneMonth, Action onSixMonths, Action<string> otherwise)
    {
        if (this == OneMonth) onOneMonth();
        else if (this == SixMonths) onSixMonths();
        else otherwise(Value);
    }
}
