using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MemoryType>))]
public sealed class MemoryType : OpenStringEnum<MemoryType>
{
    private MemoryType(string value) : base(value)
    {
    }

    public static readonly MemoryType SessionSummary = new("SESSION_SUMMARY");

    public TResult Match<TResult>(Func<TResult> onSessionSummary, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SessionSummary => onSessionSummary(),
            _ => otherwise(Value)
        };

    public void Match(Action onSessionSummary, Action<string> otherwise)
    {
        if (this == SessionSummary) onSessionSummary();
        else otherwise(Value);
    }
}
