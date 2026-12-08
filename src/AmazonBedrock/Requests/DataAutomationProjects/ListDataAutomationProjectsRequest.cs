using AmazonBedrock.Models;

namespace AmazonBedrock.Requests.DataAutomationProjects;

/// <summary>
/// The inputs of the ListDataAutomationProjects operation.
/// </summary>
public sealed record ListDataAutomationProjectsRequest
{
    public DataAutomationProjectsRequestListDataAutomationProjects? Body { get; init; }
}
