using AmazonBedrock.Models.Enums;

namespace AmazonBedrock.Requests.Operations;

/// <summary>
/// The inputs of the GetAutomatedReasoningPolicyBuildWorkflowResultAssets operation.
/// </summary>
public sealed record GetAutomatedReasoningPolicyBuildWorkflowResultAssetsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the Automated Reasoning policy whose build workflow assets you want to retrieve.
    /// </summary>
    public required string PolicyArn { get; init; }

    /// <summary>
    /// The unique identifier of the build workflow whose result assets you want to retrieve.
    /// </summary>
    public required string BuildWorkflowId { get; init; }

    /// <summary>
    /// The type of asset to retrieve (e.g., BUILD_LOG, QUALITY_REPORT, POLICY_DEFINITION, GENERATED_TEST_CASES, POLICY_SCENARIOS, FIDELITY_REPORT, ASSET_MANIFEST, SOURCE_DOCUMENT).
    /// </summary>
    public required AssetTypeGetAutomatedReasoningPolicyBuildWorkflowResultAssets AssetType { get; init; }

    /// <summary>
    /// The unique identifier of the specific asset to retrieve when multiple assets of the same type exist. This is required when retrieving SOURCE_DOCUMENT assets, as multiple source documents may have been used in the workflow. The asset ID can be obtained from the asset manifest.
    /// </summary>
    public string? AssetId { get; init; }
}
