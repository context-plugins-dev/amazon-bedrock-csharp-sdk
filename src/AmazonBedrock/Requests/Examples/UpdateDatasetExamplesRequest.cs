using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.Examples;

/// <summary>
/// The inputs of the UpdateDatasetExamples operation.
/// </summary>
public sealed record UpdateDatasetExamplesRequest
{
    /// <summary>
    /// The unique identifier of the dataset.
    /// </summary>
    public required string DatasetId { get; init; }

    public DatasetsExamplesUpdateRequest? Body { get; init; }
}
