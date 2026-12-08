using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The location of the API key credential. This field specifies where in the request the API key should be placed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CredentialLocation>))]
public sealed class CredentialLocation : OpenStringEnum<CredentialLocation>
{
    private CredentialLocation(string value) : base(value)
    {
    }

    public static readonly CredentialLocation Header = new("HEADER");

    public static readonly CredentialLocation QueryParameter = new("QUERY_PARAMETER");

    public TResult Match<TResult>(Func<TResult> onHeader,
        Func<TResult> onQueryParameter,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Header => onHeader(),
            _ when this == QueryParameter => onQueryParameter(),
            _ => otherwise(Value)
        };

    public void Match(Action onHeader, Action onQueryParameter, Action<string> otherwise)
    {
        if (this == Header) onHeader();
        else if (this == QueryParameter) onQueryParameter();
        else otherwise(Value);
    }
}
