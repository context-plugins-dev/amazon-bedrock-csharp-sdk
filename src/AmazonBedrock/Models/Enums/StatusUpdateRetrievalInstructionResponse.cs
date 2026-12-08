using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// Whether the instruction can be used. An update never lowers status. Unchanged from the previous value on this response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateRetrievalInstructionResponse>))]
public sealed class StatusUpdateRetrievalInstructionResponse : OpenStringEnum<StatusUpdateRetrievalInstructionResponse>
{
    private StatusUpdateRetrievalInstructionResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateRetrievalInstructionResponse Active = new("ACTIVE");

    public static readonly StatusUpdateRetrievalInstructionResponse Inactive = new("INACTIVE");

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
