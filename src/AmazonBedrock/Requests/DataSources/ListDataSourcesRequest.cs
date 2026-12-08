using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataSources;

/// <summary>
/// The inputs of the ListDataSources operation.
/// </summary>
public sealed record ListDataSourcesRequest
{
    /// <summary>
    /// The unique identifier of the knowledge base for which to return a list of information.
    /// </summary>
    public required string KnowledgeBaseId { get; init; }

    public KnowledgebasesDatasourcesRequestListDataSources? Body { get; init; }
}
