using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of data source.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockDataSourcesApi>))]
public sealed class TypeAmazonBedrockDataSourcesApi : OpenStringEnum<TypeAmazonBedrockDataSourcesApi>
{
    private TypeAmazonBedrockDataSourcesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockDataSourcesApi S3 = new("S3");

    public static readonly TypeAmazonBedrockDataSourcesApi Web = new("WEB");

    public static readonly TypeAmazonBedrockDataSourcesApi Confluence = new("CONFLUENCE");

    public static readonly TypeAmazonBedrockDataSourcesApi Salesforce = new("SALESFORCE");

    public static readonly TypeAmazonBedrockDataSourcesApi Sharepoint = new("SHAREPOINT");

    public static readonly TypeAmazonBedrockDataSourcesApi Custom = new("CUSTOM");

    public static readonly TypeAmazonBedrockDataSourcesApi RedshiftMetadata = new("REDSHIFT_METADATA");

    public static readonly TypeAmazonBedrockDataSourcesApi ManagedKnowledgeBaseConnector = new(
        "MANAGED_KNOWLEDGE_BASE_CONNECTOR");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onWeb,
        Func<TResult> onConfluence,
        Func<TResult> onSalesforce,
        Func<TResult> onSharepoint,
        Func<TResult> onCustom,
        Func<TResult> onRedshiftMetadata,
        Func<TResult> onManagedKnowledgeBaseConnector,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == Web => onWeb(),
            _ when this == Confluence => onConfluence(),
            _ when this == Salesforce => onSalesforce(),
            _ when this == Sharepoint => onSharepoint(),
            _ when this == Custom => onCustom(),
            _ when this == RedshiftMetadata => onRedshiftMetadata(),
            _ when this == ManagedKnowledgeBaseConnector => onManagedKnowledgeBaseConnector(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3,
        Action onWeb,
        Action onConfluence,
        Action onSalesforce,
        Action onSharepoint,
        Action onCustom,
        Action onRedshiftMetadata,
        Action onManagedKnowledgeBaseConnector,
        Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == Web) onWeb();
        else if (this == Confluence) onConfluence();
        else if (this == Salesforce) onSalesforce();
        else if (this == Sharepoint) onSharepoint();
        else if (this == Custom) onCustom();
        else if (this == RedshiftMetadata) onRedshiftMetadata();
        else if (this == ManagedKnowledgeBaseConnector) onManagedKnowledgeBaseConnector();
        else otherwise(Value);
    }
}
