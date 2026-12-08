using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of query engine.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRedshiftQueryEngineConfiguration>))]
public sealed class TypeRedshiftQueryEngineConfiguration : OpenStringEnum<TypeRedshiftQueryEngineConfiguration>
{
    private TypeRedshiftQueryEngineConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeRedshiftQueryEngineConfiguration Serverless = new("SERVERLESS");

    public static readonly TypeRedshiftQueryEngineConfiguration Provisioned = new("PROVISIONED");

    public TResult Match<TResult>(Func<TResult> onServerless,
        Func<TResult> onProvisioned,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Serverless => onServerless(),
            _ when this == Provisioned => onProvisioned(),
            _ => otherwise(Value)
        };

    public void Match(Action onServerless, Action onProvisioned, Action<string> otherwise)
    {
        if (this == Serverless) onServerless();
        else if (this == Provisioned) onProvisioned();
        else otherwise(Value);
    }
}
