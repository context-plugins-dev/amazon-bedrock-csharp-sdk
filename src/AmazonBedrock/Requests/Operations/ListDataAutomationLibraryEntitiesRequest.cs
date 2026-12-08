using AmazonBedrock.Models;
using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListDataAutomationLibraryEntities operation.
/// </summary>
public sealed record ListDataAutomationLibraryEntitiesRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationLibrary is created
    /// </summary>
    public required string LibraryArn { get; init; }

    /// <summary>
    /// The entity type for which the entity list is requested
    /// </summary>
    public required EntityType EntityType { get; init; }

    public DataAutomationLibrariesEntityTypeEntitiesRequest? Body { get; init; }
}
