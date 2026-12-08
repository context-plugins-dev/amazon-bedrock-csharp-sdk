using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The synchronization type of the updated registry record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SynchronizationTypeUpdateRegistryRecordResponse>))]
public sealed class SynchronizationTypeUpdateRegistryRecordResponse : OpenStringEnum<SynchronizationTypeUpdateRegistryRecordResponse>
{
    private SynchronizationTypeUpdateRegistryRecordResponse(string value) : base(value)
    {
    }

    public static readonly SynchronizationTypeUpdateRegistryRecordResponse Url = new("URL");

    public TResult Match<TResult>(Func<TResult> onUrl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl, Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else otherwise(Value);
    }
}
