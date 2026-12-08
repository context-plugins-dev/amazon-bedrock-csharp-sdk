namespace AmazonBedrock.Requests.DataAutomationProjects;

/// <summary>
/// The inputs of the DeleteDataAutomationProject operation.
/// </summary>
public sealed record DeleteDataAutomationProjectRequest
{
    /// <summary>
    /// ARN generated at the server side when a DataAutomationProject is created
    /// </summary>
    public required string ProjectArn { get; init; }
}
