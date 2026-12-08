using System;
using System.Text.Json.Serialization;
using AmazonBedrock.Core.Enum;

namespace AmazonBedrock.Models.Enums;

/// <summary>
/// By default, Amazon Bedrock decides a search strategy for you. If you're using an Amazon OpenSearch Serverless vector store that contains a filterable text field, you can specify whether to query the knowledge base with a HYBRID search using both vector embeddings and raw text, or SEMANTIC search using only vector embeddings. For other vector store configurations, only SEMANTIC search is available.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OverrideSearchTypeAmazonBedrockEvaluationJobsApi>))]
public sealed class OverrideSearchTypeAmazonBedrockEvaluationJobsApi : OpenStringEnum<OverrideSearchTypeAmazonBedrockEvaluationJobsApi>
{
    private OverrideSearchTypeAmazonBedrockEvaluationJobsApi(string value) : base(value)
    {
    }

    public static readonly OverrideSearchTypeAmazonBedrockEvaluationJobsApi Hybrid = new("HYBRID");

    public static readonly OverrideSearchTypeAmazonBedrockEvaluationJobsApi Semantic = new("SEMANTIC");

    public TResult Match<TResult>(Func<TResult> onHybrid, Func<TResult> onSemantic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hybrid => onHybrid(),
            _ when this == Semantic => onSemantic(),
            _ => otherwise(Value)
        };

    public void Match(Action onHybrid, Action onSemantic, Action<string> otherwise)
    {
        if (this == Hybrid) onHybrid();
        else if (this == Semantic) onSemantic();
        else otherwise(Value);
    }
}
