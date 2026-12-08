using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.CustomModels;

/// <summary>
/// The inputs of the CreateCustomModel operation.
/// </summary>
public sealed record CreateCustomModelRequest
{
    public CustomModelsCreateCustomModelRequest? Body { get; init; }
}
