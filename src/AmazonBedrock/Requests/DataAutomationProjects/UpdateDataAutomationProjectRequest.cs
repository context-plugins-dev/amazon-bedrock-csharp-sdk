using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationProjects;

/// <summary>
/// The inputs of the UpdateDataAutomationProject operation.
/// </summary>
public sealed record UpdateDataAutomationProjectRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationProject is created
    /// </summary>
    public required string ProjectArn { get; init; }

    public DataAutomationProjectsRequestUpdateDataAutomationProject? Body { get; init; }
}
