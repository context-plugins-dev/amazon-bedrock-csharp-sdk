using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether the agent-generated answer is written back to the given short-term memory session, and applies only when sessionBinding is set. Valid values: DEFAULT (default) – Specifies that the question and the agent-generated answer are persisted to the session as a single event. This value requires generateResponse to be true. NONE – Specifies that the session is left unchanged.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PersistenceMode>))]
public sealed class PersistenceMode : OpenStringEnum<PersistenceMode>
{
    private PersistenceMode(string value) : base(value)
    {
    }

    public static readonly PersistenceMode Default = new("DEFAULT");

    public static readonly PersistenceMode None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onDefault, Func<TResult> onNone, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onNone, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
