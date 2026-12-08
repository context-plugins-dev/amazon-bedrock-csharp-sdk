using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The data storage service to use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRedshiftQueryEngineStorageConfiguration>))]
public sealed class TypeRedshiftQueryEngineStorageConfiguration : OpenStringEnum<TypeRedshiftQueryEngineStorageConfiguration>
{
    private TypeRedshiftQueryEngineStorageConfiguration(string value) : base(value)
    {
    }

    public static readonly TypeRedshiftQueryEngineStorageConfiguration Redshift = new("REDSHIFT");

    public static readonly TypeRedshiftQueryEngineStorageConfiguration AwsDataCatalog = new("AWS_DATA_CATALOG");

    public TResult Match<TResult>(Func<TResult> onRedshift,
        Func<TResult> onAwsDataCatalog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Redshift => onRedshift(),
            _ when this == AwsDataCatalog => onAwsDataCatalog(),
            _ => otherwise(Value)
        };

    public void Match(Action onRedshift, Action onAwsDataCatalog, Action<string> otherwise)
    {
        if (this == Redshift) onRedshift();
        else if (this == AwsDataCatalog) onAwsDataCatalog();
        else otherwise(Value);
    }
}
