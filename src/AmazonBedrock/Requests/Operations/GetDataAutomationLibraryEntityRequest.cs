using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetDataAutomationLibraryEntity operation.
/// </summary>
public sealed record GetDataAutomationLibraryEntityRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }

    /// <summary>
    /// The entity type for which the entity is requested
    /// </summary>
    public required EntityType EntityType { get; init; }

    /// <summary>
    /// Unique identifier for the entity
    /// </summary>
    public required string EntityId { get; init; }
}
