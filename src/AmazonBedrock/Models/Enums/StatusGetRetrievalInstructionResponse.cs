using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Specifies whether you can use the instruction. You can resolve only an ACTIVE instruction at retrieval time. Monotone: INACTIVE to ACTIVE once, never back. Numbered versions are always ACTIVE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetRetrievalInstructionResponse>))]
public sealed class StatusGetRetrievalInstructionResponse : OpenStringEnum<StatusGetRetrievalInstructionResponse>
{
    private StatusGetRetrievalInstructionResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetRetrievalInstructionResponse Active = new("ACTIVE");

    public static readonly StatusGetRetrievalInstructionResponse Inactive = new("INACTIVE");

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
