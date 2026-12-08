using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Examples;

/// <summary>
/// The inputs of the DeleteDatasetExamples operation.
/// </summary>
public sealed record DeleteDatasetExamplesRequest
{
    /// <summary>
    /// The unique identifier of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsExamplesDeleteRequest? Body { get; init; }
}
