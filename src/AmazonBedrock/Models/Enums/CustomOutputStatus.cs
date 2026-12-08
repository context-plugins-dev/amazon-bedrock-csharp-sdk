using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Status of blueprint match
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomOutputStatus>))]
public sealed class CustomOutputStatus : OpenStringEnum<CustomOutputStatus>
{
    private CustomOutputStatus(string value) : base(value)
    {
    }

    public static readonly CustomOutputStatus MatchMember = new("MATCH");

    public static readonly CustomOutputStatus NoMatch = new("NO_MATCH");

    public TResult Match<TResult>(Func<TResult> onMatchMember,
        Func<TResult> onNoMatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MatchMember => onMatchMember(),
            _ when this == NoMatch => onNoMatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatchMember, Action onNoMatch, Action<string> otherwise)
    {
        if (this == MatchMember) onMatchMember();
        else if (this == NoMatch) onNoMatch();
        else otherwise(Value);
    }
}
