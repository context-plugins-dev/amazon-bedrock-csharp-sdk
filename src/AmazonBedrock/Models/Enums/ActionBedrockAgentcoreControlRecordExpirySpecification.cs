using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action to apply to the existing record expiry (long-term memory time-to-live) configuration. Set to REMOVE to remove a previously configured time-to-live so that newer records no longer expire. This value is not applicable on create paths.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionBedrockAgentcoreControlRecordExpirySpecification>))]
public sealed class ActionBedrockAgentcoreControlRecordExpirySpecification : OpenStringEnum<ActionBedrockAgentcoreControlRecordExpirySpecification>
{
    private ActionBedrockAgentcoreControlRecordExpirySpecification(string value) : base(value)
    {
    }

    public static readonly ActionBedrockAgentcoreControlRecordExpirySpecification Remove = new("REMOVE");

    public TResult Match<TResult>(Func<TResult> onRemove, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Remove => onRemove(),
            _ => otherwise(Value)
        };

    public void Match(Action onRemove, Action<string> otherwise)
    {
        if (this == Remove) onRemove();
        else otherwise(Value);
    }
}
