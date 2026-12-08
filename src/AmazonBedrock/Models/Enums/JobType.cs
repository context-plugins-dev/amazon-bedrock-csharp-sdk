using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the evaluation job is automated or human-based.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<JobType>))]
public sealed class JobType : OpenStringEnum<JobType>
{
    private JobType(string value) : base(value)
    {
    }

    public static readonly JobType Human = new("Human");

    public static readonly JobType Automated = new("Automated");

    public TResult Match<TResult>(Func<TResult> onHuman, Func<TResult> onAutomated, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Human => onHuman(),
            _ when this == Automated => onAutomated(),
            _ => otherwise(Value)
        };

    public void Match(Action onHuman, Action onAutomated, Action<string> otherwise)
    {
        if (this == Human) onHuman();
        else if (this == Automated) onAutomated();
        else otherwise(Value);
    }
}
