namespace AmazonBedrock.Requests.Guardrails;

/// <summary>
/// The inputs of the ListGuardrails operation.
/// </summary>
public sealed record ListGuardrailsRequest
{
    /// <summary>
    /// The unique identifier of the guardrail. This can be an ID or the ARN.
    /// </summary>
    public string? GuardrailIdentifier { get; init; }

    /// <summary>
    /// The maximum number of results to return in the response.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// If there are more results than were returned in the response, the response returns a nextToken that you can send in another ListGuardrails request to see the next batch of results.
    /// </summary>
    public string? NextToken { get; init; }
}
