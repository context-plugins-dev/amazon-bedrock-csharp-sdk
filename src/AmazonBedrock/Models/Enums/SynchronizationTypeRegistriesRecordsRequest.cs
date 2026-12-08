using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of synchronization to use for keeping the record metadata up to date from an external source. Possible values include FROM_URL and NONE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SynchronizationTypeRegistriesRecordsRequest>))]
public sealed class SynchronizationTypeRegistriesRecordsRequest : OpenStringEnum<SynchronizationTypeRegistriesRecordsRequest>
{
    private SynchronizationTypeRegistriesRecordsRequest(string value) : base(value)
    {
    }

    public static readonly SynchronizationTypeRegistriesRecordsRequest Url = new("URL");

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
