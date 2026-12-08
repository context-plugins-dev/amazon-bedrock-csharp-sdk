using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationProjects;

/// <summary>
/// The inputs of the CreateDataAutomationProject operation.
/// </summary>
public sealed record CreateDataAutomationProjectRequest
{
    public DataAutomationProjectsRequest? Body { get; init; }
}
