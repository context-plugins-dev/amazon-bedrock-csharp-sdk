namespace AmazonBedrock.Requests.CustomModels;

/// <summary>
/// The inputs of the GetCustomModel operation.
/// </summary>
public sealed record GetCustomModelRequest
{
    /// <summary>
    /// Name or Amazon Resource Name (ARN) of the custom model.
    /// </summary>
    public required string ModelIdentifier { get; init; }
}
