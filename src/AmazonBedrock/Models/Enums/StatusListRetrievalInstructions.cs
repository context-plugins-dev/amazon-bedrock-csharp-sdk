using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListRetrievalInstructions>))]
public sealed class StatusListRetrievalInstructions : OpenStringEnum<StatusListRetrievalInstructions>
{
    private StatusListRetrievalInstructions(string value) : base(value)
    {
    }

    public static readonly StatusListRetrievalInstructions Active = new("ACTIVE");

    public static readonly StatusListRetrievalInstructions Inactive = new("INACTIVE");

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
