using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The action to apply to the existing record expiry configuration. Set to REMOVE to remove a previously configured expiry so that the records no longer expire. This value does not apply when creating records.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionAmazonBedrockMemoryrecordsApi>))]
public sealed class ActionAmazonBedrockMemoryrecordsApi : OpenStringEnum<ActionAmazonBedrockMemoryrecordsApi>
{
    private ActionAmazonBedrockMemoryrecordsApi(string value) : base(value)
    {
    }

    public static readonly ActionAmazonBedrockMemoryrecordsApi Remove = new("REMOVE");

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
