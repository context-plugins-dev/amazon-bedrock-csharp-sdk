using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// The type of data that the data source is converted into for the knowledge base. Choose MANAGED to create a managed knowledge base.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonBedrockKnowledgeBasesApi>))]
public sealed class TypeAmazonBedrockKnowledgeBasesApi : OpenStringEnum<TypeAmazonBedrockKnowledgeBasesApi>
{
    private TypeAmazonBedrockKnowledgeBasesApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonBedrockKnowledgeBasesApi Vector = new("VECTOR");

    public static readonly TypeAmazonBedrockKnowledgeBasesApi Kendra = new("KENDRA");

    public static readonly TypeAmazonBedrockKnowledgeBasesApi Sql = new("SQL");

    public static readonly TypeAmazonBedrockKnowledgeBasesApi Managed = new("MANAGED");

    public TResult Match<TResult>(Func<TResult> onVector,
        Func<TResult> onKendra,
        Func<TResult> onSql,
        Func<TResult> onManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vector => onVector(),
            _ when this == Kendra => onKendra(),
            _ when this == Sql => onSql(),
            _ when this == Managed => onManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onVector, Action onKendra, Action onSql, Action onManaged, Action<string> otherwise)
    {
        if (this == Vector) onVector();
        else if (this == Kendra) onKendra();
        else if (this == Sql) onSql();
        else if (this == Managed) onManaged();
        else otherwise(Value);
    }
}
