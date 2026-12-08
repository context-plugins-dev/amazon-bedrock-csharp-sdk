using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Examples;

/// <summary>
/// The inputs of the AddDatasetExamples operation.
/// </summary>
public sealed record AddDatasetExamplesRequest
{
    /// <summary>
    /// The unique identifier of the dataset to add examples to.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsExamplesAddRequest? Body { get; init; }
}
