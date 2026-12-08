namespace AmazonBedrock.Requests.PolicyEngines;

/// <summary>
/// The inputs of the ListPolicyEngines operation.
/// </summary>
public sealed record ListPolicyEnginesRequest
{
    /// <summary>
    /// A pagination token returned from a previous ListPolicyEngines call. Use this token to retrieve the next page of results when the response is paginated.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policy engines to return in a single response. If not specified, the default is 10 policy engines per page, with a maximum of 100 per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
