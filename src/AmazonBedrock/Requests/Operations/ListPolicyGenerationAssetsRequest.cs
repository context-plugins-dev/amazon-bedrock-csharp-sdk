namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the ListPolicyGenerationAssets operation.
/// </summary>
public sealed record ListPolicyGenerationAssetsRequest
{
    /// <summary>
    /// The unique identifier of the policy generation request whose assets are to be retrieved. This must be a valid generation ID from a previous StartPolicyGeneration call that has completed processing.
    /// </summary>
    public required string PolicyGenerationId { get; init; }

    /// <summary>
    /// The unique identifier of the policy engine associated with the policy generation request. This provides the context for the generation operation and ensures assets are retrieved from the correct policy engine.
    /// </summary>
    public required string PolicyEngineId { get; init; }

    /// <summary>
    /// A pagination token returned from a previous ListPolicyGenerationAssets call. Use this token to retrieve the next page of assets when the response is paginated due to large numbers of generated policy options.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of policy generation assets to return in a single response. If not specified, the default is 10 assets per page, with a maximum of 100 per page. This helps control response size when dealing with policy generations that produce many alternative policy options.
    /// </summary>
    public int? MaxResults { get; init; }
}
