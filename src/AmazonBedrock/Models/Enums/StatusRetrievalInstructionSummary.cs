using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether the instruction can be used. Only ACTIVE is resolvable at retrieval time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRetrievalInstructionSummary>))]
public sealed class StatusRetrievalInstructionSummary : OpenStringEnum<StatusRetrievalInstructionSummary>
{
    private StatusRetrievalInstructionSummary(string value) : base(value)
    {
    }

    public static readonly StatusRetrievalInstructionSummary Active = new("ACTIVE");

    public static readonly StatusRetrievalInstructionSummary Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
