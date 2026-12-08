using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Commitment duration of the Provisioned Throughput.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CommitmentDuration>))]
public sealed class CommitmentDuration : OpenStringEnum<CommitmentDuration>
{
    private CommitmentDuration(string value) : base(value)
    {
    }

    public static readonly CommitmentDuration OneMonth = new("OneMonth");

    public static readonly CommitmentDuration SixMonths = new("SixMonths");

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
