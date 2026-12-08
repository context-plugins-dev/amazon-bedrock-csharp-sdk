using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationProjects;

/// <summary>
/// The inputs of the GetDataAutomationProject operation.
/// </summary>
public sealed record GetDataAutomationProjectRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationProject is created
    /// </summary>
    public required string ProjectArn { get; init; }

    public DataAutomationProjectsRequestGetDataAutomationProject? Body { get; init; }
}
