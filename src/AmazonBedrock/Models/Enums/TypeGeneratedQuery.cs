using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of transformed query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeGeneratedQuery>))]
public sealed class TypeGeneratedQuery : OpenStringEnum<TypeGeneratedQuery>
{
    private TypeGeneratedQuery(string value) : base(value)
    {
    }

    public static readonly TypeGeneratedQuery RedshiftSql = new("REDSHIFT_SQL");

    public TResult Match<TResult>(Func<TResult> onRedshiftSql, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RedshiftSql => onRedshiftSql(),
            _ => otherwise(Value)
        };

    public void Match(Action onRedshiftSql, Action<string> otherwise)
    {
        if (this == RedshiftSql) onRedshiftSql();
        else otherwise(Value);
    }
}
