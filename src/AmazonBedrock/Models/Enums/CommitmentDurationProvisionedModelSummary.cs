using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The duration for which the Provisioned Throughput was committed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CommitmentDurationProvisionedModelSummary>))]
public sealed class CommitmentDurationProvisionedModelSummary : OpenStringEnum<CommitmentDurationProvisionedModelSummary>
{
    private CommitmentDurationProvisionedModelSummary(string value) : base(value)
    {
    }

    public static readonly CommitmentDurationProvisionedModelSummary OneMonth = new("OneMonth");

    public static readonly CommitmentDurationProvisionedModelSummary SixMonths = new("SixMonths");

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
